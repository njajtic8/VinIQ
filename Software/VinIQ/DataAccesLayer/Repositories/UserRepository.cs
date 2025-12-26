using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class UserRepository : Repository<User>
    {
        public UserRepository() : base(new Database())
        {
        }

        public override int Update(User entity, bool saveChanges = true)
        {
            var existing = Entities.Find(entity.ID_User);
            if (existing == null) return 0;

            existing.FirstName = entity.FirstName;
            existing.LastName = entity.LastName;
            existing.OIB = entity.OIB;
            existing.Email = entity.Email;
            existing.Username = entity.Username;
            existing.Password = entity.Password;
            existing.Type = entity.Type;
            if (saveChanges) SaveChanges();
            return 1;
        }

        public User Authenticate(string username, string password) {
            var user = Entities.FirstOrDefault(u => u.Username == username && u.Password == password);
            return user;
        }

        public User GetWorker(string username, string password)
        {
            var user = Entities.FirstOrDefault(u => u.Username == username && u.Password == password && u.Type == "zaposlenik");
            return user;
        }

        public User GetCustomer(string username, string password)
        {
            var user = Entities.FirstOrDefault(u => u.Username == username && u.Password == password && u.Type == "Kupac");
            return user;
        }

        public User GetUserById(int userId)
        {
            return Entities.Find(userId);
        }

        public User GetUserByUsername(string username)
        {
            return Entities.FirstOrDefault(u => u.Username == username);
        }
    }
}
