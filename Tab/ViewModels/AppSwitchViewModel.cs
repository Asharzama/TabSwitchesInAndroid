using Microsoft.Maui.ApplicationModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Tab.Services;
using System.Collections.ObjectModel;

namespace Tab.ViewModels
{
    public partial class AppSwitchViewModel : ObservableObject
    {
        private readonly IAppSwitchService _appSwitchService;

        [ObservableProperty]
        private string currentApp;

        public ObservableCollection<string> SwitchHistory { get; } = new();

        public AppSwitchViewModel(IAppSwitchService appSwitchService)
        {
            _appSwitchService = appSwitchService;
            _appSwitchService.OnAppSwitched += HandleAppSwitched;
        }

        [RelayCommand]
        public async Task StartMonitoring() => await _appSwitchService.StartMonitoringAsync();

        [RelayCommand]
        public async Task StopMonitoring() => await _appSwitchService.StopMonitoringAsync();

        private void HandleAppSwitched(string fromApp, string toApp)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                CurrentApp = toApp;

                // Insert a clean log entry: Previous App ? Current App
                SwitchHistory.Insert(0, $"{DateTime.Now:T}: {fromApp} ? {toApp}");
            });
        }
    }
}
