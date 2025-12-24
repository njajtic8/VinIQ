using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class WineRepository : Repository<Wine>
    {
        public WineRepository() : base(new Database())
        {
        }

        public override int Update(Wine entity, bool saveChanges = true)
        {

            

             var existing = Entities.Find(entity.Id_Wine);
            if (existing == null) return 0;

             existing.Name = entity.Name;
            existing.Sort = entity.Sort;
            existing.VintageYear = entity.VintageYear;
            existing.Price = entity.Price;

            if (saveChanges) SaveChanges();
            return 1;
        }
        }


       
    }

