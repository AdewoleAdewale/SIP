#pragma once
#include <string>
namespace sipcore {
struct AccountOptions { std::string extension,password,domain,transport,outboundProxy,displayName; int port=5060; };
class ISipEngine {
public:
    virtual ~ISipEngine()=default;
    virtual int initialize(const std::string&,int)=0; virtual int shutdown()=0;
    virtual int registerAccount(const AccountOptions&)=0; virtual int unregisterAccount()=0;
    virtual int makeCall(const std::string&)=0; virtual int answerCall(const std::string&)=0;
    virtual int rejectCall(const std::string&,int)=0; virtual int hangupCall(const std::string&,int)=0;
    virtual int setMute(const std::string&,bool)=0; virtual int setHold(const std::string&,bool)=0;
    virtual int sendDtmf(const std::string&,const std::string&)=0;
    virtual int refreshAudioDevices()=0; virtual int selectAudioDevices(const std::string&,const std::string&)=0;
};
ISipEngine& engine();
}
