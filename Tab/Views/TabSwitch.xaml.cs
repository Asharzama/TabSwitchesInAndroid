using Tab.Services;
using Tab.ViewModels;

namespace Tab.Views;

public partial class TabSwitch : ContentPage
{
	public TabSwitch(IAppSwitchService appSwitchService)
	{

        InitializeComponent();
        BindingContext = new AppSwitchViewModel(appSwitchService);

    }
}