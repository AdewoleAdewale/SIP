using System.Diagnostics;
using System.Text;
using Microsoft.UI.Xaml;

namespace SIPCore.Maui.WinUI;

public partial class App : MauiWinUIApplication
{
    private static readonly object LogLock = new();

    private static readonly string CrashLogDirectory =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "SIPCore",
            "Logs");

    private static readonly string CrashLogPath =
        Path.Combine(
            CrashLogDirectory,
            "maui-windows-crash.log");

    public App()
    {
        /*
         * Register handlers before InitializeComponent where
         * possible so startup exceptions can be captured.
         */
        UnhandledException += OnWinUiUnhandledException;

        AppDomain.CurrentDomain.UnhandledException +=
            OnAppDomainUnhandledException;

        TaskScheduler.UnobservedTaskException +=
            OnUnobservedTaskException;

        try
        {
            InitializeComponent();

            WriteDiagnostic(
                "SIPCore Windows MAUI App initialized successfully.");
        }
        catch (Exception exception)
        {
            WriteException(
                "App.InitializeComponent failed",
                exception);

            BreakIntoDebugger(exception);

            throw;
        }
    }

    protected override MauiApp CreateMauiApp()
    {
        try
        {
            WriteDiagnostic(
                "Creating SIPCore MauiApp.");

            var app =
                MauiProgram.CreateMauiApp();

            WriteDiagnostic(
                "SIPCore MauiApp created successfully.");

            return app;
        }
        catch (Exception exception)
        {
            WriteException(
                "MauiProgram.CreateMauiApp failed",
                exception);

            BreakIntoDebugger(exception);

            throw;
        }
    }

    private static void OnWinUiUnhandledException(
        object sender,
        Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        var exception =
            e.Exception
            ?? new InvalidOperationException(
                "WinUI reported an unhandled exception " +
                "without exception details.");

        WriteException(
            "WINUI UNHANDLED EXCEPTION",
            exception);

        /*
         * Leave this false. Marking an unknown exception as
         * handled may leave MAUI or WinUI in an invalid state.
         */
        e.Handled = false;

        BreakIntoDebugger(exception);
    }

    private static void OnAppDomainUnhandledException(
        object sender,
        System.UnhandledExceptionEventArgs e)
    {
        var exception =
            e.ExceptionObject as Exception
            ?? new InvalidOperationException(
                $"Unhandled non-Exception object: " +
                $"{e.ExceptionObject}");

        WriteException(
            $"APPDOMAIN UNHANDLED EXCEPTION. " +
            $"IsTerminating={e.IsTerminating}",
            exception);

        BreakIntoDebugger(exception);
    }

    private static void OnUnobservedTaskException(
        object? sender,
        UnobservedTaskExceptionEventArgs e)
    {
        WriteException(
            "UNOBSERVED TASK EXCEPTION",
            e.Exception);

        /*
         * The error is logged. Mark it observed so finalizer
         * processing does not raise it again.
         */
        e.SetObserved();

        BreakIntoDebugger(e.Exception);
    }

    private static void BreakIntoDebugger(
        Exception exception)
    {
        Debug.WriteLine(
            "==============================================");

        Debug.WriteLine(
            "SIPCORE MAUI EXCEPTION");

        Debug.WriteLine(
            exception.ToString());

        Debug.WriteLine(
            $"Crash log: {CrashLogPath}");

        Debug.WriteLine(
            "==============================================");

#if DEBUG
        if (Debugger.IsAttached)
        {
            Debugger.Break();
        }
#endif
    }

    private static void WriteException(
        string source,
        Exception exception)
    {
        var builder =
            new StringBuilder();

        builder.AppendLine();
        builder.AppendLine(
            "============================================================");

        builder.AppendLine(
            $"Timestamp UTC: {DateTimeOffset.UtcNow:O}");

        builder.AppendLine(
            $"Source: {source}");

        builder.AppendLine(
            $"Process: {Environment.ProcessPath}");

        builder.AppendLine(
            $"Process ID: {Environment.ProcessId}");

        builder.AppendLine(
            $"64-bit process: {Environment.Is64BitProcess}");

        builder.AppendLine(
            $".NET version: {Environment.Version}");

        builder.AppendLine(
            $"OS version: {Environment.OSVersion}");

        builder.AppendLine(
            $"Current directory: {Environment.CurrentDirectory}");

        AppendException(
            builder,
            exception,
            0);

        builder.AppendLine(
            "============================================================");

        WriteLog(
            builder.ToString());
    }

    private static void AppendException(
        StringBuilder builder,
        Exception exception,
        int depth)
    {
        var indent =
            new string(
                ' ',
                depth * 4);

        builder.AppendLine(
            $"{indent}Exception type: " +
            $"{exception.GetType().FullName}");

        builder.AppendLine(
            $"{indent}Message: {exception.Message}");

        builder.AppendLine(
            $"{indent}HResult: 0x{exception.HResult:X8}");

        if (!string.IsNullOrWhiteSpace(
                exception.Source))
        {
            builder.AppendLine(
                $"{indent}Source assembly: " +
                $"{exception.Source}");
        }

        if (!string.IsNullOrWhiteSpace(
                exception.StackTrace))
        {
            builder.AppendLine(
                $"{indent}Stack trace:");

            builder.AppendLine(
                exception.StackTrace);
        }

        if (exception is AggregateException aggregate)
        {
            var flattened =
                aggregate.Flatten();

            for (var index = 0;
                 index < flattened.InnerExceptions.Count;
                 index++)
            {
                builder.AppendLine(
                    $"{indent}Aggregate inner exception " +
                    $"{index + 1}:");

                AppendException(
                    builder,
                    flattened.InnerExceptions[index],
                    depth + 1);
            }

            return;
        }

        if (exception.InnerException is not null)
        {
            builder.AppendLine(
                $"{indent}Inner exception:");

            AppendException(
                builder,
                exception.InnerException,
                depth + 1);
        }
    }

    private static void WriteDiagnostic(
        string message)
    {
        var entry =
            $"[{DateTimeOffset.UtcNow:O}] " +
            $"{message}";

        WriteLog(entry);
    }

    private static void WriteLog(
        string message)
    {
        try
        {
            lock (LogLock)
            {
                Directory.CreateDirectory(
                    CrashLogDirectory);

                File.AppendAllText(
                    CrashLogPath,
                    message +
                    Environment.NewLine);
            }
        }
        catch (Exception loggingException)
        {
            Debug.WriteLine(
                "SIPCore could not write the MAUI crash log:");

            Debug.WriteLine(
                loggingException.ToString());
        }

        Debug.WriteLine(message);
    }
}