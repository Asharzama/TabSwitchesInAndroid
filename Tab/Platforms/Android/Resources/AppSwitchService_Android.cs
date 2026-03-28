#if ANDROID
using Android.App;
using Android.App.Usage;
using Android.Content;
using OS = Android.OS;
using Application = Android.App.Application;
using Android.Provider;
using Tab.Services;

namespace Tab.Platforms.Android
{
    public class AppSwitchService_Android : Java.Lang.Object, IAppSwitchService
    {
        private bool _isMonitoring;
        private string _lastPackage;
        private long _lastTimestamp;
        private CancellationTokenSource _cts;

        public event Action<string, string> OnAppSwitched;

        public Task StartMonitoringAsync()
        {
            if (_isMonitoring)
                return Task.CompletedTask;

            _isMonitoring = true;
            _cts = new CancellationTokenSource();
            _lastTimestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            Task.Run(() => MonitorLoopAsync(_cts.Token));
            return Task.CompletedTask;
        }

        public Task StopMonitoringAsync()
        {
            _isMonitoring = false;
            _cts?.Cancel();
            return Task.CompletedTask;
        }

        private async Task MonitorLoopAsync(CancellationToken token)
        {
            var context = Application.Context;
            var usm = (UsageStatsManager)context.GetSystemService(Context.UsageStatsService);

            // Check permission
            if (!HasUsageAccessPermission(context))
            {
                var intent = new Intent(Settings.ActionUsageAccessSettings);
                intent.AddFlags(ActivityFlags.NewTask);
                context.StartActivity(intent);
                return;
            }

            while (!token.IsCancellationRequested)
            {
                long now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var events = usm.QueryEvents(_lastTimestamp, now);
                var eventObj = new UsageEvents.Event();

                while (events.HasNextEvent)
                {
                    events.GetNextEvent(eventObj);
                    if (eventObj.EventType == UsageEventType.MoveToForeground)
                    {
                        string pkg = eventObj.PackageName;

                        // Get app name from package
                        string appName = pkg;
                        try
                        {
                            var pm = context.PackageManager;
                            var info = pm.GetApplicationInfo(pkg, 0);
                            appName = pm.GetApplicationLabel(info);
                        }
                        catch
                        {
                            appName = pkg; // fallback to package if lookup fails
                        }

                        if (appName != _lastPackage && !string.IsNullOrEmpty(_lastPackage))
                        {
                            OnAppSwitched?.Invoke(_lastPackage, appName);
                        }

                        _lastPackage = appName;
                    }
                }

                _lastTimestamp = now;
                await Task.Delay(3000, token); // poll every 3 seconds
            }
        }


        private bool HasUsageAccessPermission(Context context)
        {
            var appOps = (AppOpsManager)context.GetSystemService(Context.AppOpsService);
            var mode = appOps.CheckOpNoThrow(AppOpsManager.OpstrGetUsageStats,
                OS.Process.MyUid(), context.PackageName);
            return mode == AppOpsManagerMode.Allowed;
        }
    }
}
#endif
