using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;
using Punto5Raul.Models;
using ModelContact = Punto5Raul.Models.Contact;
using System.Linq;

namespace Punto5Raul.Services
{
    public class DatabaseService
    {
        private readonly SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ModelContact>().Wait();
        }

        public Task<List<ModelContact>> GetContactsAsync()
        {
            return _database.Table<ModelContact>().ToListAsync();
        }

        public Task<int> SaveContactAsync(ModelContact contact)
        {
            if (contact.Id != 0)
                return _database.UpdateAsync(contact);
            else
                return _database.InsertAsync(contact);
        }

        public Task<int> DeleteContactAsync(ModelContact contact)
        {
            return _database.DeleteAsync(contact);
        }

        public Task<List<ModelContact>> SearchContactsAsync(string query)
        {
            return _database.Table<ModelContact>()
                .Where(c => c.Name.Contains(query) || (c.Phone != null && c.Phone.Contains(query)))
                .ToListAsync();
        }
    }
}
