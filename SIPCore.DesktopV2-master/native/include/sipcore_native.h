#pragma once
#include <stddef.h>

#if defined(_WIN32)
  #if defined(SIPCORE_NATIVE_EXPORTS)
    #define SC_API __declspec(dllexport)
  #else
    #define SC_API __declspec(dllimport)
  #endif
  #define SC_CALL __cdecl
#else
  #define SC_API __attribute__((visibility("default")))
  #define SC_CALL
#endif

#ifdef __cplusplus
extern "C" {
#endif

enum sc_result {
    SC_OK = 0,
    SC_E_INVALID_ARGUMENT = -1,
    SC_E_NOT_INITIALIZED = -2,
    SC_E_ALREADY_INITIALIZED = -3,
    SC_E_ENGINE = -4,
    SC_E_NOT_REGISTERED = -5,
    SC_E_NO_ACTIVE_CALL = -6,
    SC_E_BUFFER_TOO_SMALL = -7,
    SC_E_NOT_SUPPORTED = -8
};

SC_API const char* SC_CALL sc_version(void);
SC_API int SC_CALL sc_initialize(const char* user_agent, int log_level);
SC_API int SC_CALL sc_shutdown(void);
SC_API int SC_CALL sc_register_account(const char* extension, const char* password,
    const char* domain, const char* transport, int port,
    const char* outbound_proxy, const char* display_name);
SC_API int SC_CALL sc_unregister_account(void);
SC_API int SC_CALL sc_make_call(const char* destination);
SC_API int SC_CALL sc_answer_call(const char* call_id);
SC_API int SC_CALL sc_reject_call(const char* call_id, int status_code);
SC_API int SC_CALL sc_hangup_call(const char* call_id, int status_code);
SC_API int SC_CALL sc_set_mute(const char* call_id, int muted);
SC_API int SC_CALL sc_set_hold(const char* call_id, int held);
SC_API int SC_CALL sc_send_dtmf(const char* call_id, const char* digits);
SC_API int SC_CALL sc_get_state_json(char* buffer, int buffer_size);
SC_API int SC_CALL sc_get_audio_devices_json(char* buffer, int buffer_size);
SC_API int SC_CALL sc_select_audio_devices(const char* input_device_id, const char* output_device_id);
SC_API int SC_CALL sc_get_last_error(char* buffer, int buffer_size);

#ifdef __cplusplus
}
#endif
