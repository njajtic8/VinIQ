using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class CustomerRepository : Repository<Customer>
    {
        public CustomerRepository() : base(new Database())
        {
        }

        public IQueryable<Customer> GetCustomers()
        {
            var sql = from c in Entities
                      select c;
            return sql;
        }
        public Customer GetCustomerById(int customerId)
        {
            var sql = from c in Entities
                      where c.Id_Customer == customerId
                      select c;
            return sql.FirstOrDefault();
        }
        public int RemoveCustomer(Customer customer, bool saveChanges = true)
        {
            var item = Entities.FirstOrDefault(c => c.Id_Customer == customer.Id_Customer);
            if (item == null) return 0;
            Entities.Remove(item);
            if (saveChanges)
                return Context.SaveChanges();
            return 1;
        }
        public int AddCustomer(Customer customer, bool saveChanges = true)
        {
            Entities.Add(customer);
            if (saveChanges)
                return Context.SaveChanges();
            return 1;
        }

        public override int Update(Customer entity, bool saveChanges)
        {
            var sql = from c in Entities
                      where c.Id_Customer == entity.Id_Customer
                      select c;
            var item = sql.FirstOrDefault();
            if (item == null) return 0;
            item.Id_Customer = entity.Id_Customer;
            item.FirstName = entity.FirstName;
            item.LastName = entity.LastName;
            item.OIB = entity.OIB;
            item.Email = entity.Email;
            item.Username = entity.Username;
            if (!string.IsNullOrWhiteSpace(entity.Password))
            {
                item.Password = entity.Password;
            }

            return Context.SaveChanges();
        }
    }
}
