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

        public IQueryable<Order> GetAllFromUser(User user)
        {
            var sql = from e in Entities.Include(e => e.OrderStatu).Include(e => e.User).Include(e => e.OrderItems).Where(e => e.User.ID_User == user.ID_User)
                      select e;
            return sql;
        }

        public override int Update(Order entity, bool saveChanges =true)
        {
            var existing = Entities.Find(entity.Id_Order);
            if (existing == null) return 0;
             existing.OrderStatus_ID = entity.OrderStatus_ID;
            existing.TotalAmount = entity.TotalAmount;
            existing.Date = entity.Date;


            if (saveChanges) SaveChanges();
            return 1;
        }

        public IQueryable<OrderStatu> GetStatuses()
        {
            return Context.Set<OrderStatu>();
        }

        public Order CreateOrder (Order order)
        {
            var createdOrder = Entities.Add(order);
            SaveChanges();
            return createdOrder;
        }

        public void AddOrderItem(OrderItem orderItem)
        {
            Context.OrderItems.Add(orderItem);
            SaveChanges();
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            return Context.OrderItems
                .Include("Wine")
                .Where(oi => oi.Id_Order == orderId)
                .ToList();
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
