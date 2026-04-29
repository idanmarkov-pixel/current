using IdanMarkovApp.ViewModels;

namespace IdanMarkovApp.Views;

public partial class MainPageView : ContentPage
{
	public MainPageView(MainPageViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}