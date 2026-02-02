using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class UserCustomerRepository : Repository<User>
    {
        private const string CUSTOMER_TYPE = "kupac";

        public UserCustomerRepository() : base(new Database())
        {
        }
        public IQueryable<User> GetCustomers()
        {
            var sql = from u in Entities
                      where u.Type == CUSTOMER_TYPE
                      select u;

            return sql;
        }

        public User GetCustomerById(int userId)
        {
            var sql = from u in Entities
                      where u.ID_User == userId && u.Type == CUSTOMER_TYPE
                      select u;

            return sql.FirstOrDefault();
        }

        public bool ExistsUsername(string username, int? excludeUserId = null)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;

            var q = Entities.Where(u => u.Username == username);
            if (excludeUserId.HasValue)
                q = q.Where(u => u.ID_User != excludeUserId.Value);

            return q.Any();
        }

        public bool ExistsEmail(string email, int? excludeUserId = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;

            var q = Entities.Where(u => u.Email == email);
            if (excludeUserId.HasValue)
                q = q.Where(u => u.ID_User != excludeUserId.Value);

            return q.Any();
        }

        public bool ExistsOib(string oib, int? excludeUserId = null)
        {
            if (string.IsNullOrWhiteSpace(oib)) return false;

            var q = Entities.Where(u => u.OIB == oib);
            if (excludeUserId.HasValue)
                q = q.Where(u => u.ID_User != excludeUserId.Value);

            return q.Any();
        }

        public int RemoveCustomer(User customer, bool saveChanges = true)
        {
            if (customer == null) return 0;

            var item = Entities.FirstOrDefault(u => u.ID_User == customer.ID_User && u.Type == CUSTOMER_TYPE);
            if (item == null) return 0;

            Entities.Remove(item);

            if (saveChanges)
                return Context.SaveChanges();

            return 1;
        }

        public int AddCustomer(User customer, bool saveChanges = true)
        {
            if (customer == null) return 0;

            customer.Type = CUSTOMER_TYPE;

            Entities.Add(customer);

            if (saveChanges)
                return Context.SaveChanges();

            return 1;
        }

        public override int Update(User entity, bool saveChanges = true)
        {
            if (entity == null) return 0;

            var sql = from u in Entities
                      where u.ID_User == entity.ID_User && u.Type == CUSTOMER_TYPE
                      select u;

            var item = sql.FirstOrDefault();
            if (item == null) return 0;

            item.FirstName = entity.FirstName;
            item.LastName = entity.LastName;
            item.OIB = entity.OIB;
            item.Email = entity.Email;
            item.Username = entity.Username;
            item.Adresa = entity.Adresa;

            if (!string.IsNullOrWhiteSpace(entity.Password))
                item.Password = entity.Password;

            if (saveChanges)
                return Context.SaveChanges();

            return 1;
        }

        public IQueryable<User> FilterCustomers(string nameOrSurname, string oib, string email, string username)
        {
            var q = GetCustomers();

            if (!string.IsNullOrWhiteSpace(nameOrSurname))
            {
                string term = nameOrSurname.Trim();
                q = q.Where(u => u.FirstName.Contains(term) || u.LastName.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(oib))
            {
                string term = oib.Trim();
                q = q.Where(u => u.OIB.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                string term = email.Trim();
                q = q.Where(u => u.Email.Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                string term = username.Trim();
                q = q.Where(u => u.Username.Contains(term));
            }

            return q;
        }
    }

}

