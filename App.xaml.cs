

namespace ProjectOne
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Set default window size for mobile devices
            var window = new Window(new AppShell());
            window.Width = 375;
            window.Height = 812;
            window.MinimumWidth = 320;
            window.MinimumHeight = 568;
            window.MaximumWidth = 428;
            window.MaximumHeight = 926;

            return window;
        }
    }
}