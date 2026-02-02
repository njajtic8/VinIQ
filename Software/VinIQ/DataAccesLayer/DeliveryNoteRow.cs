using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer
{
    public class DeliveryNoteRow
    {
        public int Id_DeliveryNote { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public int Order_ID { get; set; }

        public int Customer_ID { get; set; }
        public string CustomerName { get; set; }
        public string CustomerAddress { get; set; }
    }
}
