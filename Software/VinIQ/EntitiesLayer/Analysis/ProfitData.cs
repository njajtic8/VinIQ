using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer.Analysis
{
    public class ProfitData
    {
        public DateTime Date { get; set; }     
        public string ObjectKey { get; set; }  
        public decimal Revenue { get; set; }
        public decimal Cost { get; set; }
        public decimal Profit => Revenue - Cost;
    }
}
