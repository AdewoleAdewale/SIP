using System.Runtime.InteropServices;

namespace SIPCore.Maui.Telephony;

internal sealed class SipCoreNativeBridge : IDisposable
{
    private const int BufferSize = 8192;
    private readonly object _sync = new();

    private IntPtr _library;
    private bool _initialized;
    private bool _disposed;

    private readonly InitializeDelegate _initialize;
    private readonly SimpleDelegate _shutdown;
    private readonly RegisterAccountDelegate _registerAccount;
    private readonly SimpleDelegate _unregisterAccount;
    private readonly OneStringDelegate _makeCall;
    private readonly OneStringDelegate _answerCall;
    private readonly HangupCallDelegate _hangupCall;
    private readonly ToggleDelegate _setMute;
    private readonly ToggleDelegate _setHold;
    private readonly TwoStringsDelegate _sendDtmf;
    private readonly BufferDelegate _getState;
    private readonly BufferDelegate _getLastError;

    public SipCoreNativeBridge(string nativeLibraryPath)
    {
        if (string.IsNullOrWhiteSpace(nativeLibraryPath))
            throw new ArgumentException("The native SIPCore library path is required.", nameof(nativeLibraryPath));

        if (!File.Exists(nativeLibraryPath))
            throw new FileNotFoundException("The SIPCore native telephony library was not found.", nativeLibraryPath);

        _library = NativeLibrary.Load(nativeLibraryPath);

        try
        {
            _initialize = LoadFunction<InitializeDelegate>("sc_initialize");
            _shutdown = LoadFunction<SimpleDelegate>("sc_shutdown");
            _registerAccount = LoadFunction<RegisterAccountDelegate>("sc_register_account");
            _unregisterAccount = LoadFunction<SimpleDelegate>("sc_unregister_account");
            _makeCall = LoadFunction<OneStringDelegate>("sc_make_call");
            _answerCall = LoadFunction<OneStringDelegate>("sc_answer_call");
            _hangupCall = LoadFunction<HangupCallDelegate>("sc_hangup_call");
            _setMute = LoadFunction<ToggleDelegate>("sc_set_mute");
            _setHold = LoadFunction<ToggleDelegate>("sc_set_hold");
            _sendDtmf = LoadFunction<TwoStringsDelegate>("sc_send_dtmf");
            _getState = LoadFunction<BufferDelegate>("sc_get_state_json");
            _getLastError = LoadFunction<BufferDelegate>("sc_get_last_error");
        }
        catch
        {
            NativeLibrary.Free(_library);
            _library = IntPtr.Zero;
            throw;
        }
    }

    public int Initialize(string userAgent, int logLevel)
    {
        lock (_sync)
        {
            ThrowIfDisposed();
            if (_initialized) return 0;
            var result = _initialize(userAgent ?? string.Empty, logLevel);
            if (result == 0) _initialized = true;
            return result;
        }
    }

    public int Register(string extension, string password, string domain, string transport, int port, string proxy, string displayName)
    {
        lock (_sync)
        {
            ThrowIfDisposed();
            return _registerAccount(extension ?? string.Empty, password ?? string.Empty, domain ?? string.Empty,
                transport ?? string.Empty, port, proxy ?? string.Empty, displayName ?? string.Empty);
        }
    }

    public int Unregister()
    {
        lock (_sync)
        {
            ThrowIfDisposed();
            return !_initialized ? 0 : _unregisterAccount();
        }
    }

    public int MakeCall(string destination) { lock (_sync) { ThrowIfDisposed(); return _makeCall(destination ?? string.Empty); } }
    public int Answer(string callId) { lock (_sync) { ThrowIfDisposed(); return _answerCall(callId ?? string.Empty); } }
    public int Hangup(string callId, int statusCode) { lock (_sync) { ThrowIfDisposed(); return _hangupCall(callId ?? string.Empty, statusCode); } }
    public int Mute(string callId, bool muted) { lock (_sync) { ThrowIfDisposed(); return _setMute(callId ?? string.Empty, muted ? 1 : 0); } }
    public int Hold(string callId, bool held) { lock (_sync) { ThrowIfDisposed(); return _setHold(callId ?? string.Empty, held ? 1 : 0); } }
    public int Dtmf(string callId, string digits) { lock (_sync) { ThrowIfDisposed(); return _sendDtmf(callId ?? string.Empty, digits ?? string.Empty); } }
    public string GetState() { lock (_sync) { ThrowIfDisposed(); return !_initialized ? string.Empty : ReadNativeString(_getState); } }
    public string GetLastError() { lock (_sync) { return _disposed || _library == IntPtr.Zero ? string.Empty : ReadNativeString(_getLastError); } }

    public int Shutdown()
    {
        lock (_sync)
        {
            if (_disposed || !_initialized) return 0;
            var result = _shutdown();
            _initialized = false;
            return result;
        }
    }

    private string ReadNativeString(BufferDelegate nativeFunction)
    {
        var buffer = Marshal.AllocHGlobal(BufferSize);
        try
        {
            var length = nativeFunction(buffer, BufferSize);
            if (length <= 0) return string.Empty;
            return Marshal.PtrToStringUTF8(buffer, Math.Min(length, BufferSize - 1)) ?? string.Empty;
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    private TDelegate LoadFunction<TDelegate>(string functionName) where TDelegate : Delegate
    {
        if (!NativeLibrary.TryGetExport(_library, functionName, out var pointer))
            throw new MissingMethodException($"The native function '{functionName}' was not found.");
        return Marshal.GetDelegateForFunctionPointer<TDelegate>(pointer);
    }

    private void ThrowIfDisposed()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_library == IntPtr.Zero) throw new InvalidOperationException("The SIPCore native library is unavailable.");
    }

    public void Dispose()
    {
        lock (_sync)
        {
            if (_disposed) return;
            try
            {
                if (_initialized)
                {
                    _shutdown();
                    _initialized = false;
                }
            }
            catch { }

            // Do not unload PJSIP manually. Windows unloads it safely at process exit.
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int InitializeDelegate([MarshalAs(UnmanagedType.LPUTF8Str)] string userAgent, int logLevel);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int SimpleDelegate();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int RegisterAccountDelegate([MarshalAs(UnmanagedType.LPUTF8Str)] string extension, [MarshalAs(UnmanagedType.LPUTF8Str)] string password, [MarshalAs(UnmanagedType.LPUTF8Str)] string domain, [MarshalAs(UnmanagedType.LPUTF8Str)] string transport, int port, [MarshalAs(UnmanagedType.LPUTF8Str)] string proxy, [MarshalAs(UnmanagedType.LPUTF8Str)] string displayName);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int OneStringDelegate([MarshalAs(UnmanagedType.LPUTF8Str)] string value);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int TwoStringsDelegate([MarshalAs(UnmanagedType.LPUTF8Str)] string first, [MarshalAs(UnmanagedType.LPUTF8Str)] string second);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int HangupCallDelegate([MarshalAs(UnmanagedType.LPUTF8Str)] string callId, int statusCode);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int ToggleDelegate([MarshalAs(UnmanagedType.LPUTF8Str)] string callId, int enabled);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int BufferDelegate(IntPtr buffer, int bufferSize);
}
