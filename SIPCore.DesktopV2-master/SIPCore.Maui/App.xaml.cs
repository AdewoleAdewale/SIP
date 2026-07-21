using Microsoft.Maui.Controls;

namespace SIPCore.Maui;

public partial class App : Application
{
    private readonly MainPage _mainPage;
    private DateTime? _suspendedTimeMarker;
    private const double InactivityThresholdMinutes = 1;
    private bool _isSplashOverlayActive; // Declared backing variable for state safety

    public App(MainPage mainPage)
    {
        InitializeComponent();
        _mainPage = mainPage;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // 1. Create the window container using your primary shell page context
        var window = new Window(_mainPage);

        // 2. Wire Up Window Lifecycle and Security Events inside the correct scope
        window.Deactivated += (sender, e) =>
        {
            // Trigger snapshot privacy shield immediately
            TriggerPrivacyShield();

            // Log exact moment application becomes minimized/suspended
            _suspendedTimeMarker = DateTime.UtcNow;
        };

        window.Activated += (sender, e) =>
        {
            if (_suspendedTimeMarker.HasValue)
            {
                var totalMinutesAsleep = (DateTime.UtcNow - _suspendedTimeMarker.Value).TotalMinutes;

                if (totalMinutesAsleep >= InactivityThresholdMinutes)
                {
                    // Reset marker loop bounds safety check
                    _suspendedTimeMarker = null;

                    // Enforce application to fire full loading sequence.
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        // Force open Splash overlay screen over current view hierarchy
                        _isSplashOverlayActive = false;
                        TriggerPrivacyShield();
                    });
                }
            }
        };

        // 3. Complete the expected method code path by returning the initialized window instance
        return window;
    }

    private void TriggerPrivacyShield()
    {
        // Thread-safe wrapper framework for privacy overlay injection
        MainThread.BeginInvokeOnMainThread(() =>
        {
            // Include your concrete Splash screen instantiation/routing logic here 
            // e.g., currentWindow.Page = new SplashPage(...);
        });
    }
}