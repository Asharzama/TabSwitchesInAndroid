namespace Tab.Services
{
    public interface IAppSwitchService
    {
        event Action<string, string> OnAppSwitched;

        Task StartMonitoringAsync();
        Task StopMonitoringAsync();
    }
}
