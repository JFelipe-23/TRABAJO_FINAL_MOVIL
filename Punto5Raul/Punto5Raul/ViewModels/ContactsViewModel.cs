using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Punto5Raul.Models;
using ModelContact = Punto5Raul.Models.Contact;
using Punto5Raul.Services;
using Microsoft.Maui.Controls;

namespace Punto5Raul.ViewModels
{
    public class ContactsViewModel : INotifyPropertyChanged
    {
        private readonly DatabaseService _database;

        public event PropertyChangedEventHandler PropertyChanged;

        private ObservableCollection<ModelContact> _contacts = new ObservableCollection<ModelContact>();
        public ObservableCollection<ModelContact> Contacts
        {
            get => _contacts;
            set { _contacts = value; OnPropertyChanged(); }
        }

        private ModelContact _currentContact;
        public ModelContact CurrentContact
        {
            get => _currentContact;
            set { _currentContact = value; OnPropertyChanged(); }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); }
        }

        public ICommand LoadContactsCommand { get; }
        public ICommand SaveContactCommand { get; }
        public ICommand DeleteContactCommand { get; }
        public ICommand EditContactCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand NewContactCommand { get; }

        public ContactsViewModel(DatabaseService database)
        {
            _database = database;
            LoadContactsCommand = new Command(async () => await LoadContacts());
            SaveContactCommand = new Command(async () => await SaveContact());
            DeleteContactCommand = new Command<ModelContact>(async c => await DeleteContact(c));
            EditContactCommand = new Command<object>(async obj => await EditContact(obj));
            SearchCommand = new Command(async () => await Search());
            NewContactCommand = new Command(async () => await NewContact());

            // Inicializar
            _ = LoadContacts();
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public async Task LoadContacts()
        {
            var list = await _database.GetContactsAsync();
            Contacts = new ObservableCollection<ModelContact>(list);
        }

        public async Task SaveContact()
        {
            if (CurrentContact == null) return;
            if (string.IsNullOrWhiteSpace(CurrentContact.Name))
            {
                await Shell.Current.DisplayAlert("Validación", "El nombre es requerido.", "Aceptar");
                return;
            }
            if (CurrentContact.CreatedAt == default)
                CurrentContact.CreatedAt = System.DateTime.Now;
            await _database.SaveContactAsync(CurrentContact);
            await LoadContacts();
            await Shell.Current.GoToAsync("..");
        }

        private async Task EditContact(object parameter)
        {
            if (parameter == null) return;
            // SelectionChanged passes SelectionChangedEventArgs or the item depending on platform; manejar ambos
            ModelContact? selected = null;
            if (parameter is Microsoft.Maui.Controls.SelectionChangedEventArgs sce)
            {
                selected = sce.CurrentSelection?.FirstOrDefault() as ModelContact;
            }
            else if (parameter is ModelContact mc)
            {
                selected = mc;
            }

            if (selected == null) return;
            CurrentContact = selected;
            await Shell.Current.GoToAsync(nameof(Views.ContactDetailPage));
        }

        public async Task DeleteContact(ModelContact contact)
        {
            if (contact == null) return;
            bool confirm = await Shell.Current.DisplayAlert("Confirmar", $"¿Eliminar a {contact.Name}?", "Sí", "No");
            if (confirm)
            {
                await _database.DeleteContactAsync(contact);
                await LoadContacts();
            }
        }

        public async Task Search()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
                await LoadContacts();
            else
            {
                var results = await _database.SearchContactsAsync(SearchText);
                Contacts = new ObservableCollection<ModelContact>(results);
            }
        }

        public async Task NewContact()
        {
            CurrentContact = new ModelContact();
            await Shell.Current.GoToAsync(nameof(Views.ContactDetailPage));
        }
    }
}
