using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer.Analysis
{
    public class ProfitReport
    {
        public ProfitCriteria Criteria { get; set; }
        public List<ProfitData> Items { get; set; } = new List<ProfitData>();

        public decimal TotalRevenue => Items.Sum(x => x.Revenue);
        public decimal TotalCost => Items.Sum(x => x.Cost);
        public decimal TotalProfit => Items.Sum(x => x.Profit);
    }
}
