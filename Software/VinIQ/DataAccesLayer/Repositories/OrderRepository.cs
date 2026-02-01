using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class OrderRepository : Repository<Order>
    {

        public OrderRepository() : base(new Database())
        {
        }

        public override IQueryable<Order> GetAll()
        {
            var sql = from e in Entities.Include(e => e.OrderStatu).Include(e => e.User).Include(e => e.OrderItems)
                      select e;
            return sql;
        }
     
        public override int Update(Order entity, bool saveChanges =true)
        {
            var existing = Entities.Find(entity.Id_Order);
            if (existing == null) return 0;
             existing.OrderStatus_ID = entity.OrderStatus_ID;
 

            if (saveChanges) SaveChanges();
            return 1;
        }

        public IQueryable<OrderStatu> GetStatuses()
        {
            return Context.Set<OrderStatu>();
        }
        public IQueryable<Order> GetOrderWithDetails(int orderId)
        {
            var sql = from o in Entities
                      .Include(e => e.OrderStatu)
                      .Include(e => e.User)
                      .Include(e => e.OrderItems.Select(oi => oi.Wine))
                      where o.Id_Order == orderId
                      select o;
            return sql;
        }
    }
}
