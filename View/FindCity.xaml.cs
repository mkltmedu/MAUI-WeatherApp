using ProjectOne.ViewModel;

namespace ProjectOne.View;

public partial class FindCity : ContentPage
{

    public FindCity(WeatherViewModel vm)
	{
        InitializeComponent();
		BindingContext = vm;

    }
}