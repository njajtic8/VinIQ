namespace DataAccesLayer
{
    using EntitiesLayer.Entities;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
 
    [Table("Wine")]
    public partial class Wine
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Wine()
        {
            OrderItems = new HashSet<OrderItem>();
            WarehouseItems = new HashSet<WarehouseItem>();
            Catalogs = new HashSet<Catalog>();
        }

        [Key]
        public int Id_Wine { get; set; }

        [Required]
        [StringLength(25)]
        public string Name { get; set; }

        [Required]
        [StringLength(25)]
        public string Sort { get; set; }

        public int VintageYear { get; set; }

        public int Price { get; set; }

        public int CostPrice { get; set; }

        [Column("Winery_ID")]
        public int? Winery_ID { get; set; }

        [ForeignKey("Winery_ID")]
        public virtual Winery Winery { get; set; }


        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderItem> OrderItems { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<WarehouseItem> WarehouseItems { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Catalog> Catalogs { get; set; }

        public override string ToString()
        {
            return Name;
        }
    }
}
