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
    [Table("Region")]
    public partial class Region
    {
        public Region()
        {
            Wineries = new HashSet<Winery>();
        }

        [Key]
        public int Id_Region { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        public virtual ICollection<Winery> Wineries { get; set; }
    }
}
