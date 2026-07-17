#pragma once
#include <mutex>
#include <optional>
#include <string>
#include <vector>

namespace sipcore {
struct CallState {
    std::string callId;
    std::string remoteExtension;
    std::string displayName;
    std::string state = "Idle";
    bool isIncoming = false;
    bool isMuted = false;
    bool isHeld = false;
    std::string startedAt;
    std::string statusText;
};
struct AudioDevice {
    std::string id;
    std::string name;
    bool isInput = false;
    bool isOutput = false;
    bool isDefault = false;
};
class NativeState {
public:
    void reset();
    void setRegistration(std::string value);
    void setCall(std::optional<CallState> value);
    void updateCall(const CallState& value);
    std::optional<CallState> call() const;
    void setError(std::string value);
    std::string error() const;
    std::string stateJson() const;
    void setDevices(std::vector<AudioDevice> value);
    std::string devicesJson() const;
private:
    mutable std::mutex mutex_;
    std::string registrationState_ = "Offline";
    std::optional<CallState> call_;
    std::string error_;
    std::vector<AudioDevice> devices_;
};
NativeState& state();
std::string utcNowIso8601();
}
