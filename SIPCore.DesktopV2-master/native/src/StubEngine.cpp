#include "ISipEngine.h"
#include "NativeState.h"
#include "sipcore_native.h"
#include <atomic>
namespace sipcore {
class StubEngine final : public ISipEngine {
    bool initialized_=false, registered_=false;
public:
 int initialize(const std::string&,int) override { if(initialized_) return SC_E_ALREADY_INITIALIZED; initialized_=true; state().reset(); refreshAudioDevices(); return SC_OK; }
 int shutdown() override { initialized_=registered_=false; state().reset(); return SC_OK; }
 int registerAccount(const AccountOptions& o) override { if(!initialized_) return SC_E_NOT_INITIALIZED; if(o.extension.empty()||o.password.empty()||o.domain.empty()) return SC_E_INVALID_ARGUMENT; state().setRegistration("Registering"); registered_=true; state().setRegistration("Registered"); return SC_OK; }
 int unregisterAccount() override { registered_=false; state().setRegistration("Offline"); state().setCall(std::nullopt); return SC_OK; }
 int makeCall(const std::string& d) override { if(!registered_) return SC_E_NOT_REGISTERED; CallState c; c.callId="stub-1"; c.remoteExtension=d; c.displayName=d; c.state="Calling"; c.startedAt=utcNowIso8601(); c.statusText="Stub call (no media)"; state().setCall(c); return SC_OK; }
 int answerCall(const std::string&) override { auto c=state().call(); if(!c) return SC_E_NO_ACTIVE_CALL; c->state="Connected"; c->statusText="Connected (stub)"; state().updateCall(*c); return SC_OK; }
 int rejectCall(const std::string& id,int code) override { return hangupCall(id,code); }
 int hangupCall(const std::string&,int) override { state().setCall(std::nullopt); return SC_OK; }
 int setMute(const std::string&,bool v) override { auto c=state().call(); if(!c) return SC_E_NO_ACTIVE_CALL; c->isMuted=v; state().updateCall(*c); return SC_OK; }
 int setHold(const std::string&,bool v) override { auto c=state().call(); if(!c) return SC_E_NO_ACTIVE_CALL; c->isHeld=v; c->state=v?"Held":"Connected"; state().updateCall(*c); return SC_OK; }
 int sendDtmf(const std::string&,const std::string&) override { return state().call()?SC_OK:SC_E_NO_ACTIVE_CALL; }
 int refreshAudioDevices() override { state().setDevices({{"default-input","Default microphone",true,false,true},{"default-output","Default speaker",false,true,true}}); return SC_OK; }
 int selectAudioDevices(const std::string&,const std::string&) override { return SC_OK; }
};
ISipEngine& engine(){ static StubEngine e; return e; }
}
