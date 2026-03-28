using Tab.ViewModels;
using Tab.Views;

namespace Tab

{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync(nameof(TabSwitch));
        }
    }

}
