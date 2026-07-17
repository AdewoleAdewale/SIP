#include "sipcore_native.h"
#include "ISipEngine.h"
#include "NativeState.h"
#include <algorithm>
#include <cstring>
#include <exception>
#include <string>
namespace {
int copyText(const std::string& s,char* b,int n){ if(!b||n<=0)return SC_E_INVALID_ARGUMENT; if(static_cast<int>(s.size())+1>n)return SC_E_BUFFER_TOO_SMALL; std::memcpy(b,s.data(),s.size());b[s.size()]='\0';return static_cast<int>(s.size()); }
std::string v(const char* s){return s?s:"";}
template<class F> int safe(F&& f){try{return f();}catch(const std::exception&e){sipcore::state().setError(e.what());return SC_E_ENGINE;}catch(...){sipcore::state().setError("Unknown native exception");return SC_E_ENGINE;}}
}
extern "C" {
const char* SC_CALL sc_version(void){return "0.1.0";}
int SC_CALL sc_initialize(const char* ua,int l){return safe([&]{return sipcore::engine().initialize(v(ua),l);});}
int SC_CALL sc_shutdown(void){return safe([&]{return sipcore::engine().shutdown();});}
int SC_CALL sc_register_account(const char* e,const char* p,const char* d,const char* t,int port,const char* proxy,const char* name){return safe([&]{if(!e||!p||!d)return static_cast<int>(SC_E_INVALID_ARGUMENT);sipcore::AccountOptions o{v(e),v(p),v(d),v(t),v(proxy),v(name),port};return sipcore::engine().registerAccount(o);});}
int SC_CALL sc_unregister_account(void){return safe([&]{return sipcore::engine().unregisterAccount();});}
int SC_CALL sc_make_call(const char* d){return d?safe([&]{return sipcore::engine().makeCall(v(d));}):SC_E_INVALID_ARGUMENT;}
int SC_CALL sc_answer_call(const char* id){return safe([&]{return sipcore::engine().answerCall(v(id));});}
int SC_CALL sc_reject_call(const char* id,int code){return safe([&]{return sipcore::engine().rejectCall(v(id),code);});}
int SC_CALL sc_hangup_call(const char* id,int code){return safe([&]{return sipcore::engine().hangupCall(v(id),code);});}
int SC_CALL sc_set_mute(const char* id,int m){return safe([&]{return sipcore::engine().setMute(v(id),m!=0);});}
int SC_CALL sc_set_hold(const char* id,int h){return safe([&]{return sipcore::engine().setHold(v(id),h!=0);});}
int SC_CALL sc_send_dtmf(const char* id,const char* d){return d?safe([&]{return sipcore::engine().sendDtmf(v(id),v(d));}):SC_E_INVALID_ARGUMENT;}
int SC_CALL sc_get_state_json(char* b,int n){return copyText(sipcore::state().stateJson(),b,n);}
int SC_CALL sc_get_audio_devices_json(char* b,int n){return copyText(sipcore::state().devicesJson(),b,n);}
int SC_CALL sc_select_audio_devices(const char* i,const char* o){return safe([&]{return sipcore::engine().selectAudioDevices(v(i),v(o));});}
int SC_CALL sc_get_last_error(char* b,int n){return copyText(sipcore::state().error(),b,n);}
}
