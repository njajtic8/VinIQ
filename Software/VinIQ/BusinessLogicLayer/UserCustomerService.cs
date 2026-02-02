using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class UserCustomerService
    {
        public List<User> GetCustomers()
        {
            using (var repo = new DataAccesLayer.Repositories.UserCustomerRepository())
            {
                return repo.GetCustomers().ToList();
            }
        }

        public User GetCustomerById(int userId)
        {
            using (var repo = new DataAccesLayer.Repositories.UserCustomerRepository())
            {
                return repo.GetCustomerById(userId);
            }
        }

        public bool RemoveCustomer(User customer)
        {
            using (var repo = new DataAccesLayer.Repositories.UserCustomerRepository())
            {
                return repo.RemoveCustomer(customer) > 0;
            }
        }

        public bool AddCustomer(User customer)
        {
            using (var repo = new DataAccesLayer.Repositories.UserCustomerRepository())
            {
                return repo.AddCustomer(customer) > 0;
            }
        }

        public bool UpdateCustomer(User customer)
        {
            using (var repo = new DataAccesLayer.Repositories.UserCustomerRepository())
            {
                return repo.Update(customer, true) > 0;
            }
        }

        public List<User> FilterCustomers(string nameOrSurname, string oib, string email, string username)
        {
            using (var repo = new DataAccesLayer.Repositories.UserCustomerRepository())
            {
                return repo.FilterCustomers(nameOrSurname, oib, email, username).ToList();
            }
        }

        public bool UsernameExists(string username, int? excludeUserId = null)
        {
            using (var repo = new DataAccesLayer.Repositories.UserCustomerRepository())
            {
                return repo.ExistsUsername(username, excludeUserId);
            }
        }

        public bool EmailExists(string email, int? excludeUserId = null)
        {
            using (var repo = new DataAccesLayer.Repositories.UserCustomerRepository())
            {
                return repo.ExistsEmail(email, excludeUserId);
            }
        }

        public bool OibExists(string oib, int? excludeUserId = null)
        {
            using (var repo = new DataAccesLayer.Repositories.UserCustomerRepository())
            {
                return repo.ExistsOib(oib, excludeUserId);
            }
        }
    }
}
