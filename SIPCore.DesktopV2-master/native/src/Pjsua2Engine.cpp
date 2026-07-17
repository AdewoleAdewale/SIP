#include "ISipEngine.h"
#include "NativeState.h"
#include "sipcore_native.h"
#include <pjsua2.hpp>
#include <algorithm>
#include <cctype>
#include <memory>
#include <mutex>
#include <sstream>

namespace sipcore {
class Pjsua2Engine;
class NativeCall final : public pj::Call {
public:
 NativeCall(pj::Account& a,int id=PJSUA_INVALID_ID):pj::Call(a,id){}
 void onCallState(pj::OnCallStateParam&) override;
 void onCallMediaState(pj::OnCallMediaStateParam&) override;
 bool muted=false,held=false,incoming=false;
};
class NativeAccount final : public pj::Account {
public:
 void onRegState(pj::OnRegStateParam&) override;
 void onIncomingCall(pj::OnIncomingCallParam& prm) override;
};
class Pjsua2Engine final : public ISipEngine {
public:
 int initialize(const std::string&,int) override; int shutdown() override;
 int registerAccount(const AccountOptions&) override; int unregisterAccount() override;
 int makeCall(const std::string&) override; int answerCall(const std::string&) override;
 int rejectCall(const std::string&,int) override; int hangupCall(const std::string&,int) override;
 int setMute(const std::string&,bool) override; int setHold(const std::string&,bool) override;
 int sendDtmf(const std::string&,const std::string&) override;
 int refreshAudioDevices() override; int selectAudioDevices(const std::string&,const std::string&) override;
 void setIncoming(std::unique_ptr<NativeCall> c){ std::lock_guard l(m_); call_=std::move(c); }
 NativeCall* call(){ std::lock_guard l(m_); return call_.get(); }
 void clearCall(int id){ std::lock_guard l(m_); if(call_ && call_->getId()==id) call_.reset(); }
 void ensureThread(){ if(ep_ && !ep_->libIsThreadRegistered()) ep_->libRegisterThread("sipcore-native"); }
private:
 std::mutex m_; std::unique_ptr<pj::Endpoint> ep_; std::unique_ptr<NativeAccount> account_; std::unique_ptr<NativeCall> call_; int transportId_=-1;
};
static Pjsua2Engine* g_engine=nullptr;
static std::string lower(std::string s){ std::transform(s.begin(),s.end(),s.begin(),[](unsigned char c){return char(std::tolower(c));}); return s; }
static int fail(const pj::Error& e){ state().setError(e.info()); return SC_E_ENGINE; }

void NativeAccount::onRegState(pj::OnRegStateParam&){ try { auto i=getInfo(); state().setRegistration(i.regIsActive&&i.regStatus/100==2?"Registered":(i.regStatus>=300?"Failed":"Registering")); if(i.regStatus>=300) state().setError(i.regStatusText); } catch(const pj::Error& e){ state().setError(e.info()); } }
void NativeAccount::onIncomingCall(pj::OnIncomingCallParam& prm){
 try { auto c=std::make_unique<NativeCall>(*this,prm.callId); c->incoming=true; auto i=c->getInfo(); CallState s; s.callId=std::to_string(prm.callId); s.remoteExtension=i.remoteUri; s.displayName=i.remoteUri; s.state="Ringing"; s.isIncoming=true; s.startedAt=utcNowIso8601(); s.statusText="Incoming call"; state().setCall(s); g_engine->setIncoming(std::move(c)); }
 catch(const pj::Error& e){ state().setError(e.info()); }
}
void NativeCall::onCallState(pj::OnCallStateParam&){
 try { auto i=getInfo(); CallState s; s.callId=std::to_string(getId()); s.remoteExtension=i.remoteUri; s.displayName=i.remoteUri; s.isIncoming=incoming; s.isMuted=muted; s.isHeld=held; s.startedAt=utcNowIso8601(); s.statusText=i.lastReason;
 switch(i.state){ case PJSIP_INV_STATE_INCOMING: case PJSIP_INV_STATE_EARLY:s.state="Ringing";break; case PJSIP_INV_STATE_CALLING:s.state="Calling";break; case PJSIP_INV_STATE_CONFIRMED:s.state=held?"Held":"Connected";break; case PJSIP_INV_STATE_DISCONNECTED:s.state="Ended";break; default:s.state="Idle"; }
 state().updateCall(s); if(i.state==PJSIP_INV_STATE_DISCONNECTED){ state().setCall(std::nullopt); if(g_engine) g_engine->clearCall(getId()); }
 } catch(const pj::Error& e){ state().setError(e.info()); }
}
void NativeCall::onCallMediaState(pj::OnCallMediaStateParam&){
 try { auto info=getInfo(); for(unsigned i=0;i<info.media.size();++i){ if(info.media[i].type==PJMEDIA_TYPE_AUDIO && info.media[i].status==PJSUA_CALL_MEDIA_ACTIVE){ auto audio=getAudioMedia(int(i)); auto& adm=pj::Endpoint::instance().audDevManager(); adm.getCaptureDevMedia().startTransmit(audio); audio.startTransmit(adm.getPlaybackDevMedia()); } } }
 catch(const pj::Error& e){ state().setError(e.info()); }
}
int Pjsua2Engine::initialize(const std::string& ua,int log){
 if(ep_) return SC_E_ALREADY_INITIALIZED; try { state().reset(); ep_=std::make_unique<pj::Endpoint>(); ep_->libCreate(); pj::EpConfig cfg; cfg.uaConfig.userAgent=ua; cfg.logConfig.level=log; cfg.logConfig.consoleLevel=log; cfg.medConfig.clockRate=16000; cfg.medConfig.sndClockRate=16000; cfg.medConfig.ecTailLen=200; ep_->libInit(cfg); ep_->libStart(); g_engine=this; refreshAudioDevices(); return SC_OK; } catch(const pj::Error& e){ ep_.reset(); return fail(e); }
}
int Pjsua2Engine::shutdown(){ try { ensureThread(); if(account_) account_->shutdown(); call_.reset(); account_.reset(); if(ep_){ep_->libDestroy();ep_.reset();} g_engine=nullptr; state().reset(); return SC_OK; } catch(const pj::Error& e){return fail(e);} }
int Pjsua2Engine::registerAccount(const AccountOptions& o){
 if(!ep_) return SC_E_NOT_INITIALIZED; try { ensureThread(); const auto t=lower(o.transport); pj::TransportConfig tc; tc.port=static_cast<unsigned>(o.port); pjsip_transport_type_e type=t=="tls"?PJSIP_TRANSPORT_TLS:(t=="tcp"?PJSIP_TRANSPORT_TCP:PJSIP_TRANSPORT_UDP); if(transportId_<0) transportId_=ep_->transportCreate(type,tc); pj::AccountConfig ac; ac.idUri="sip:"+o.extension+"@"+o.domain; ac.regConfig.registrarUri="sip:"+o.domain+":"+std::to_string(o.port); ac.sipConfig.authCreds.push_back(pj::AuthCredInfo("digest","*",o.extension,0,o.password)); if(!o.outboundProxy.empty()) ac.sipConfig.proxies.push_back(o.outboundProxy); account_=std::make_unique<NativeAccount>(); state().setRegistration("Registering"); account_->create(ac); return SC_OK; } catch(const pj::Error& e){state().setRegistration("Failed");return fail(e);} }
int Pjsua2Engine::unregisterAccount(){ if(!account_) return SC_OK; try{ensureThread();pj::AccountInfo ai=account_->getInfo();pj::AccountConfig cfg;account_->setRegistration(false);account_.reset();state().setRegistration("Offline");state().setCall(std::nullopt);return SC_OK;}catch(const pj::Error&e){return fail(e);} }
int Pjsua2Engine::makeCall(const std::string& d){ if(!account_) return SC_E_NOT_REGISTERED; try{ensureThread();auto c=std::make_unique<NativeCall>(*account_);pj::CallOpParam prm(true);std::string uri=d.rfind("sip:",0)==0?d:"sip:"+d+"@"+account_->getInfo().uri.substr(account_->getInfo().uri.find('@')+1);c->makeCall(uri,prm);CallState s;s.callId=std::to_string(c->getId());s.remoteExtension=d;s.displayName=d;s.state="Calling";s.startedAt=utcNowIso8601();s.statusText="Calling";state().setCall(s);setIncoming(std::move(c));return SC_OK;}catch(const pj::Error&e){return fail(e);} }
int Pjsua2Engine::answerCall(const std::string&){auto*c=call();if(!c)return SC_E_NO_ACTIVE_CALL;try{ensureThread();pj::CallOpParam p;p.statusCode=PJSIP_SC_OK;c->answer(p);return SC_OK;}catch(const pj::Error&e){return fail(e);} }
int Pjsua2Engine::rejectCall(const std::string& id,int code){return hangupCall(id,code?code:486);}
int Pjsua2Engine::hangupCall(const std::string&,int code){auto*c=call();if(!c)return SC_E_NO_ACTIVE_CALL;try{ensureThread();pj::CallOpParam p;p.statusCode=static_cast<pjsip_status_code>(code?code:PJSIP_SC_DECLINE);c->hangup(p);return SC_OK;}catch(const pj::Error&e){return fail(e);} }
int Pjsua2Engine::setMute(const std::string&,bool m){auto*c=call();if(!c)return SC_E_NO_ACTIVE_CALL;try{ensureThread();auto audio=c->getAudioMedia(-1);auto& cap=ep_->audDevManager().getCaptureDevMedia();if(m)cap.stopTransmit(audio);else cap.startTransmit(audio);c->muted=m;return SC_OK;}catch(const pj::Error&e){return fail(e);} }
int Pjsua2Engine::setHold(const std::string&,bool h){auto*c=call();if(!c)return SC_E_NO_ACTIVE_CALL;try{ensureThread();pj::CallOpParam p(true);if(h)c->setHold(p);else c->reinvite(p);c->held=h;return SC_OK;}catch(const pj::Error&e){return fail(e);} }
int Pjsua2Engine::sendDtmf(const std::string&,const std::string& d){auto*c=call();if(!c)return SC_E_NO_ACTIVE_CALL;try{ensureThread();c->dialDtmf(d);return SC_OK;}catch(const pj::Error&e){return fail(e);} }
int Pjsua2Engine::refreshAudioDevices(){ if(!ep_) return SC_E_NOT_INITIALIZED; try{ensureThread();auto ds=ep_->audDevManager().enumDev2();std::vector<AudioDevice> out;for(size_t i=0;i<ds.size();++i){AudioDevice d;d.id=std::to_string(i);d.name=ds[i].name;d.isInput=ds[i].inputCount>0;d.isOutput=ds[i].outputCount>0;out.push_back(d);}state().setDevices(std::move(out));return SC_OK;}catch(const pj::Error&e){return fail(e);} }
int Pjsua2Engine::selectAudioDevices(const std::string& in,const std::string& out){ if(!ep_)return SC_E_NOT_INITIALIZED;try{ensureThread();if(!in.empty())ep_->audDevManager().setCaptureDev(std::stoi(in));if(!out.empty())ep_->audDevManager().setPlaybackDev(std::stoi(out));return SC_OK;}catch(const std::exception&e){state().setError(e.what());return SC_E_ENGINE;} }
ISipEngine& engine(){ static Pjsua2Engine e; return e; }
}


