using ProjectOne.View;

namespace ProjectOne
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(FindCity), typeof(FindCity));
            Routing.RegisterRoute(nameof(FiveDays), typeof(FiveDays));
        }
    }
}
