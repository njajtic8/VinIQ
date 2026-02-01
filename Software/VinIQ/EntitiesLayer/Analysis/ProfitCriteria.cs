using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer.Analysis
{
    public class ProfitCriteria
    {
        public ProfitObjectType ObjectType { get; set; }

        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }

        public int? WineId { get; set; }
        public int? CustomerId { get; set; }
        public int? WineryId { get; set; }
        public int? RegionId { get; set; }
    }
}
