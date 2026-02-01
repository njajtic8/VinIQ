using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class CustomerService
    {
        public List<Customer> GetCustomers()
        {
            using (var repo = new DataAccesLayer.Repositories.CustomerRepository())
            {
                return repo.GetCustomers().ToList();
            }
        }
        public Customer GetCustomerById(int customerId)
        {
            using (var repo = new DataAccesLayer.Repositories.CustomerRepository())
            {
                return repo.GetCustomerById(customerId);
            }
        }
        public bool RemoveCustomer(Customer customer)
        {
            using (var repo = new DataAccesLayer.Repositories.CustomerRepository())
            {
                return repo.RemoveCustomer(customer) > 0;
            }
        }
        public bool AddCustomer(Customer customer)
        {
            using (var repo = new DataAccesLayer.Repositories.CustomerRepository())
            {
                return repo.AddCustomer(customer) > 0;
            }
        }

        public bool UpdateCustomer(Customer customer)
        {
            using (var repo = new DataAccesLayer.Repositories.CustomerRepository())
            {
                return repo.Update(customer, true) > 0;
            }
        }
    }
}
