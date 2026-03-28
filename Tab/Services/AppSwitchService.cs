using System;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;

namespace Tab.Services
{
    public class AppSwitchService : IAppSwitchService
    {
        public event Action<string, string> OnAppSwitched;

        private string _currentApp = string.Empty;
        private bool _isMonitoring;

        public Task StartMonitoringAsync()
        {
            _isMonitoring = true;

#if ANDROID
            AndroidAppMonitoring();
#elif IOS
            iOSAppMonitoring();
#endif

            return Task.CompletedTask;
        }

        public Task StopMonitoringAsync()
        {
            _isMonitoring = false;
            return Task.CompletedTask;
        }

#if ANDROID
        private void AndroidAppMonitoring()
        {
            var context = Android.App.Application.Context;
            var am = (Android.App.ActivityManager)context.GetSystemService(Android.Content.Context.ActivityService);
            var pm = context.PackageManager; // PackageManager for app names

            Task.Run(async () =>
            {
                while (_isMonitoring)
                {
                    var runningApp = am.RunningAppProcesses?[0]?.ProcessName ?? "Unknown";

                    if (runningApp != _currentApp)
                    {
                        var previous = _currentApp;
                        _currentApp = runningApp;

                        // Convert package name to app name
                        string currentAppName = runningApp;
                        try
                        {
                            var info = pm.GetApplicationInfo(runningApp, 0);
                            currentAppName = pm.GetApplicationLabel(info);
                        }
                        catch
                        {
                            // fallback to package name if app info fails
                            currentAppName = runningApp;
                        }

                        string previousAppName = previous;
                        try
                        {
                            var infoPrev = pm.GetApplicationInfo(previous, 0);
                            previousAppName = pm.GetApplicationLabel(infoPrev);
                        }
                        catch { }

                        OnAppSwitched?.Invoke(previousAppName, currentAppName);
                    }

                    await Task.Delay(2000);
                }
            });
        }

#endif

#if IOS
        private void iOSAppMonitoring()
        {
            Task.Run(async () =>
            {
                while (_isMonitoring)
                {
                    var frontApp = UIKit.UIApplication.SharedApplication.ApplicationState.ToString();
                    if (frontApp != _currentApp)
                    {
                        var previous = _currentApp;
                        _currentApp = frontApp;
                        OnAppSwitched?.Invoke(previous, _currentApp);
                    }
                    await Task.Delay(2000);
                }
            });
        }
#endif
    }
}
