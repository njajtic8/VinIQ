namespace DataAccesLayer
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
 
    [Table("WarehouseItem")]
    public partial class WarehouseItem
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Warehouse_ID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Wine_ID { get; set; }
        public virtual Wine Wine { get; set; }
        public int Quantity { get; set; }

        public virtual Warehouse Warehouse { get; set; }

      
    }
}
