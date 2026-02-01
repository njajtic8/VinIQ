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


        public List<Order> GetOrdersFromUser(User user)
        {
            return orderRepository.GetAllFromUser(user).ToList();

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


            if (string.IsNullOrWhiteSpace(userEmail) || !userEmail.Contains("@"))
            {
                userEmail = null;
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
                        MailClient mail = new MailClient();
                        mail.sendMail( "Narudžba odbijena zbog nedovoljnih zaliha.", userEmail);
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

                foreach (var item in orderItems)
                {
                    int preostalaKolicina = item.Quantity;

                    foreach (var warehouse in allWarehouses)
                    {
                        if (preostalaKolicina <= 0)
                            break;

                        var warehouseItems = warehouseRepository.GetWinesFromWarehouse(warehouse).ToList();
                        var wineInWarehouse = warehouseItems.FirstOrDefault(wi => wi.Wine_ID == item.Id_Wine);

                        if (wineInWarehouse != null && wineInWarehouse.Quantity > 0)
                        {
                            int smanjiZa = Math.Min(wineInWarehouse.Quantity, preostalaKolicina);
                            wineInWarehouse.Quantity -= smanjiZa;
                            warehouseRepository.UpdateWineQuantity(wineInWarehouse);
                            preostalaKolicina -= smanjiZa;
                        }
                    }
                }

                MailClient mailPotvrda = new MailClient();
                mailPotvrda.sendMail( $"Vaša narudžba broj {createdOrder.Id_Order} je uspješno zaprimljena.", userEmail);

                return true;
            }
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            using (var orderRepository = new OrderRepository())
            {
                return orderRepository.GetOrderItems(orderId);
            }
        }
    
        
            
        public Order GetOrderWithDetails(int orderId)
        {
            using (var repo = new OrderRepository())
            {
                return repo.GetOrderWithDetails(orderId).FirstOrDefault();
            }
        }
    }
}


    


