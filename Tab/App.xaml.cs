namespace Tab
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
            Routing.RegisterRoute(nameof(Views.TabSwitch), typeof(Views.TabSwitch));
        }
    }
}
