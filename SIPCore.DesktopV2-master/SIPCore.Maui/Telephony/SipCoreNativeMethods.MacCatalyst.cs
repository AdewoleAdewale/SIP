using System.Runtime.InteropServices;

namespace SIPCore.Maui.Telephony;

internal static partial class SipCoreNativeMethods
{
    /*
     * A statically linked Apple native library is loaded from
     * the current application image through __Internal.
     */
    private const string NativeLibrary = "__Internal";

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_initialize",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int Initialize();

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_shutdown",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int Shutdown();

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_register_account",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int RegisterAccount(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string extension,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string password,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string domain,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string transport,
        int port,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string displayName);

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_unregister_account",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int UnregisterAccount();

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_make_call",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int MakeCall(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string destination);

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_answer_call",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int AnswerCall(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string callId);

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_reject_call",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int RejectCall(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string callId,
        int statusCode);

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_hangup_call",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int HangupCall(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string callId,
        int statusCode);

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_set_mute",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int SetMute(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string callId,
        [MarshalAs(UnmanagedType.I1)] bool muted);

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_set_hold",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int SetHold(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string callId,
        [MarshalAs(UnmanagedType.I1)] bool held);

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_send_dtmf",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int SendDtmf(
        [MarshalAs(UnmanagedType.LPUTF8Str)] string callId,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string digits);

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_get_state_json",
        CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr GetStateJsonPointer();

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_get_audio_devices_json",
        CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr GetAudioDevicesJsonPointer();

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_select_audio_devices",
        CallingConvention = CallingConvention.Cdecl)]
    internal static extern int SelectAudioDevices(
        int captureDeviceId,
        int playbackDeviceId);

    [DllImport(
        NativeLibrary,
        EntryPoint = "sc_get_last_error",
        CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr GetLastErrorPointer();

    internal static string GetStateJson() =>
        ConvertUtf8Pointer(
            GetStateJsonPointer());

    internal static string GetAudioDevicesJson() =>
        ConvertUtf8Pointer(
            GetAudioDevicesJsonPointer());

    internal static string GetLastError() =>
        ConvertUtf8Pointer(
            GetLastErrorPointer());

    private static string ConvertUtf8Pointer(
        IntPtr pointer)
    {
        if (pointer == IntPtr.Zero)
        {
            return string.Empty;
        }

        return Marshal.PtrToStringUTF8(pointer)
               ?? string.Empty;
    }
}