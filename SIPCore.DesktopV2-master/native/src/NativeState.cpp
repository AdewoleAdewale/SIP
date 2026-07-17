#include "NativeState.h"
#include <chrono>
#include <ctime>
#include <iomanip>
#include <sstream>

namespace {
std::string escapeJson(const std::string& s) {
    std::ostringstream o;
    for (unsigned char c : s) {
        switch (c) {
            case '"': o << "\\\""; break; case '\\': o << "\\\\"; break;
            case '\b': o << "\\b"; break; case '\f': o << "\\f"; break;
            case '\n': o << "\\n"; break; case '\r': o << "\\r"; break;
            case '\t': o << "\\t"; break;
            default:
                if (c < 0x20) o << "\\u" << std::hex << std::setw(4) << std::setfill('0') << int(c);
                else o << c;
        }
    }
    return o.str();
}
std::string q(const std::string& s) { return "\"" + escapeJson(s) + "\""; }
}

namespace sipcore {
NativeState& state() { static NativeState s; return s; }
void NativeState::reset() { std::lock_guard lock(mutex_); registrationState_="Offline"; call_.reset(); error_.clear(); devices_.clear(); }
void NativeState::setRegistration(std::string v) { std::lock_guard lock(mutex_); registrationState_=std::move(v); }
void NativeState::setCall(std::optional<CallState> v) { std::lock_guard lock(mutex_); call_=std::move(v); }
void NativeState::updateCall(const CallState& v) { std::lock_guard lock(mutex_); call_=v; }
std::optional<CallState> NativeState::call() const { std::lock_guard lock(mutex_); return call_; }
void NativeState::setError(std::string v) { std::lock_guard lock(mutex_); error_=std::move(v); }
std::string NativeState::error() const { std::lock_guard lock(mutex_); return error_; }
void NativeState::setDevices(std::vector<AudioDevice> v) { std::lock_guard lock(mutex_); devices_=std::move(v); }
std::string NativeState::stateJson() const {
    std::lock_guard lock(mutex_); std::ostringstream o;
    o << "{\"registrationState\":" << q(registrationState_) << ",\"call\":";
    if (!call_) o << "null";
    else { const auto& c=*call_; o << "{\"callId\":"<<q(c.callId)<<",\"remoteExtension\":"<<q(c.remoteExtension)
      <<",\"displayName\":"<<q(c.displayName)<<",\"state\":"<<q(c.state)
      <<",\"isIncoming\":"<<(c.isIncoming?"true":"false")<<",\"startedAt\":"<<q(c.startedAt)
      <<",\"isMuted\":"<<(c.isMuted?"true":"false")<<",\"isHeld\":"<<(c.isHeld?"true":"false")
      <<",\"statusText\":"<<q(c.statusText)<<"}"; }
    o << ",\"error\":" << (error_.empty()?"null":q(error_)) << "}"; return o.str();
}
std::string NativeState::devicesJson() const {
    std::lock_guard lock(mutex_); std::ostringstream o; o << "[";
    for(size_t i=0;i<devices_.size();++i){ if(i) o<<","; const auto& d=devices_[i];
      o<<"{\"id\":"<<q(d.id)<<",\"name\":"<<q(d.name)<<",\"isInput\":"<<(d.isInput?"true":"false")
       <<",\"isOutput\":"<<(d.isOutput?"true":"false")<<",\"isDefault\":"<<(d.isDefault?"true":"false")<<"}"; }
    o << "]"; return o.str();
}
std::string utcNowIso8601(){
    const auto now=std::chrono::system_clock::now(); const std::time_t t=std::chrono::system_clock::to_time_t(now);
    std::tm tm{};
#ifdef _WIN32
    gmtime_s(&tm,&t);
#else
    gmtime_r(&t,&tm);
#endif
    std::ostringstream o; o<<std::put_time(&tm,"%Y-%m-%dT%H:%M:%SZ"); return o.str();
}
}
