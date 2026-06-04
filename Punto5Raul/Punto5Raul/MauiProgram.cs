using Microsoft.Extensions.Logging;
using Punto5Raul.Services;
using Punto5Raul.ViewModels;
using Punto5Raul.Views;
using System.IO;
using Microsoft.Maui.Storage;

namespace Punto5Raul
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            // Registrar servicios
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "contacts.db3");
            builder.Services.AddSingleton(new DatabaseService(dbPath));
            builder.Services.AddSingleton<ContactsViewModel>();
            builder.Services.AddSingleton<ContactsPage>();
            builder.Services.AddTransient<ContactDetailPage>();

            // Registrar rutas
            Routing.RegisterRoute(nameof(ContactDetailPage), typeof(ContactDetailPage));

            var app = builder.Build();
            // Guardar el ServiceProvider para resolver en tiempo de ejecución si es necesario
            App.SetServices(app.Services);
            return app;
        }
    }
}
