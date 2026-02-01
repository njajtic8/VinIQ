using DataAccesLayer;
using DataAccesLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class OrderService
    {
        OrderRepository orderRepository = new OrderRepository();
        public List<Order> GetOrders()
        {
            return orderRepository.GetAll().ToList();

        }

        public List<OrderStatu> GetOrderStatuses()
        {
            return orderRepository.GetStatuses().ToList();
        }
        public void UpdateOrder(Order order)
        {
            orderRepository.Update(order);
        }
        
        public Order GetOrderWithDetails(int orderId)
        {
            using(var repo = new OrderRepository())
            {
                return repo.GetOrderWithDetails(orderId).FirstOrDefault();
            }
        }
    }
}
