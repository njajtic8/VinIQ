using DataAccesLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiesLayer.Entities
{
    [Table("Winery")]
    public partial class Winery
    {
        public Winery()
        {
            Wines = new HashSet<Wine>();
        }

        [Key]
        public int Id_Winery { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public int Region_ID { get; set; }
        public virtual Region Region { get; set; }

        public virtual ICollection<Wine> Wines { get; set; }
    }
}
