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

        public bool CreateOrder(int userId, List<OrderItem> orderItems, string userEmail)
        {
            if (orderItems == null || orderItems.Count == 0)
            {
                return false;
            }

            using (var warehouseRepository = new WarehouseRepository())
            using (var wineRepository = new WineRepository())
            {
                var allWarehouses = warehouseRepository.GetAll().ToList();

                foreach (var item in orderItems)
                {
                    int totalAvailable = 0;

                    foreach (var warehouse in allWarehouses)
                    {
                        var warehouseItems = warehouseRepository.GetWinesFromWarehouse(warehouse).ToList();
                        var wineInWarehouse = warehouseItems.FirstOrDefault(wi => wi.Wine_ID == item.Id_Wine);

                        if (wineInWarehouse != null)
                        {
                            totalAvailable += wineInWarehouse.Quantity;
                        }
                    }
                    if (totalAvailable < item.Quantity)
                    {
                        SendEmail(userEmail, "Narudžba odbijena zbog nedovoljnih zaliha.");
                        return false;
                    }
                }

                int totalAmount = 0;
                foreach (var item in orderItems)
                {
                    var wine = wineRepository.GetAll().FirstOrDefault(w => w.Id_Wine == item.Id_Wine);
                    if (wine != null)
                    {
                        totalAmount += wine.Price * item.Quantity;
                    }
                }
                var newOrder = new Order
                {
                    Date = DateTime.Now,
                    TotalAmount = totalAmount,
                    ID_User = userId,
                    OrderStatus_ID = 1
                };

                var createdOrder = orderRepository.CreateOrder(newOrder);


                foreach (var item in orderItems)
                {
                    item.Id_Order = createdOrder.Id_Order;
                    orderRepository.AddOrderItem(item);
                }


                SendEmail(userEmail, $"Vaša narudžba broj {createdOrder.Id_Order} je uspješno zaprimljena.");

                return true;
            }
        }

        private void SendEmail(string userEmail, string message)
        {
            try
            {
                var mailClient = new MailClient();
                mailClient.sendMail(message, userEmail);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Greška pri slanju emaila: " + ex.Message);
            }
        }
    }
}
    


