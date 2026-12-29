using ProjectOne.ViewModel;

namespace ProjectOne.View;

public partial class FiveDays : ContentPage
{
    public FiveDays(FiveDaysViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}