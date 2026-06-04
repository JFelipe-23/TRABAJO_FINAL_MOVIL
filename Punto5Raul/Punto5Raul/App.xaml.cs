using Microsoft.Extensions.DependencyInjection;

namespace Punto5Raul
{
    public partial class App : Application
    {
        public static System.IServiceProvider Services { get; private set; }

        public App()
        {
            InitializeComponent();
            // App starts in AppShell (created in CreateWindow).
            // Resource dictionaries are defined in App.xaml and will be loaded by InitializeComponent.
        }

        internal static void SetServices(System.IServiceProvider services) => Services = services;

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}