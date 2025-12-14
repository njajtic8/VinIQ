using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class CatalogRepository : Repository<Catalog>
    {
        public override int Update(Catalog entity, bool saveChanges)
        {
            throw new NotImplementedException();
        }

        public CatalogRepository() : base(new Database())
        {

        }

        public IQueryable<Wine> GetWines(int catalogId) 
        {
              var sql = from e in Entities
                        where e.Id_WineCatalog == catalogId
                         from w in e.Wines
                        select w;

            return sql;

        }

        
    }
}
