using EntitiesLayer.Analysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class AnalysisRepository : Repository<Order>
    {
        public AnalysisRepository() : base(new Database())
        {
        }

        public override int Update(Order entity, bool saveChanges = true)
        {
            throw new NotImplementedException();
        }

        public List<ProfitData> GetProfitData(ProfitCriteria criteria)
        {

            var orders = Context.Orders
                .Include("User")
                .Include("OrderItems")
                .Include("OrderItems.Wine")
                .ToList();


            if (criteria.DateFrom.HasValue)
                orders = orders.Where(o => o.Date >= criteria.DateFrom.Value).ToList();

            if (criteria.DateTo.HasValue)
                orders = orders.Where(o => o.Date <= criteria.DateTo.Value).ToList();


            if (criteria.CustomerId.HasValue)
                orders = orders.Where(o => o.ID_User == criteria.CustomerId.Value).ToList();


            var rezultat = new List<ProfitData>();

            foreach (var order in orders)
            {
                foreach (var item in order.OrderItems)
                {

                    if (criteria.WineId.HasValue && item.Id_Wine != criteria.WineId.Value)
                        continue;

                    string objectKey = OdrediObjectKey(criteria.ObjectType, order, item);

                    decimal revenue = item.Quantity * item.Wine.Price;
                    decimal cost = item.Quantity * (item.Wine.CostPrice > 0 ? item.Wine.CostPrice : item.Wine.Price * 0.6m);

                    rezultat.Add(new ProfitData
                    {
                        Date = order.Date,
                        ObjectKey = objectKey,
                        Revenue = revenue,
                        Cost = cost
                    });
                }
            }

            var grupirano = rezultat
                .GroupBy(r => r.ObjectKey)
                .Select(g => new ProfitData
                {
                    ObjectKey = g.Key,
                    Date = g.First().Date,
                    Revenue = g.Sum(x => x.Revenue),
                    Cost = g.Sum(x => x.Cost)
                })
                .OrderByDescending(x => x.Profit)
                .ToList();

            return grupirano;
        }

        private string OdrediObjectKey(ProfitObjectType objectType, Order order, OrderItem item)
        {
            switch (objectType)
            {
                case ProfitObjectType.Product:
                    return item.Wine?.Name ?? "Nepoznato";

                case ProfitObjectType.Customer:
                    return order.User != null
                        ? $"{order.User.FirstName} {order.User.LastName}"
                        : "Nepoznat";

                case ProfitObjectType.Period:
                    return $"{order.Date.Month:D2}/{order.Date.Year}";

                default:
                    return "Nepoznato";
            }
        }
    }
}

