using Microsoft.Maui.Controls;
using Punto5Raul.ViewModels;

namespace Punto5Raul.Views
{
    public partial class ContactsPage : ContentPage
    {
        public ContactsPage(ContactsViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        // Constructor parameterless for XAML/Designer; do not resolve services here to avoid null at startup
        public ContactsPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext == null)
            {
                var svc = App.Services;
                if (svc != null)
                {
                    var vm = (ContactsViewModel?)svc.GetService(typeof(ContactsViewModel));
                    if (vm != null)
                        BindingContext = vm;
                }
            }
        }

        private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BindingContext is ContactsViewModel vm)
            {
                vm.EditContactCommand.Execute(e);
            }
            // Deseleccionar para permitir re-select
            if (sender is CollectionView cv)
                cv.SelectedItem = null;
        }
    }
}
