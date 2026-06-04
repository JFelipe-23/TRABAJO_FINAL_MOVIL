using Microsoft.Maui.Controls;
using Punto5Raul.ViewModels;

namespace Punto5Raul.Views
{
    public partial class ContactDetailPage : ContentPage
    {
        public ContactDetailPage(ContactsViewModel vm)
        {
            InitializeComponent();
            BindingContext = vm;
        }

        public ContactDetailPage()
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

        private async void OnCancelClicked(object sender, System.EventArgs e)
        {
            await Shell.Current.GoToAsync("..", true);
        }
    }
}
