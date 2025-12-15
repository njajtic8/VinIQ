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

        public int RemoveFromCatalog(Catalog catalog, Wine wine, bool saveChanges = true)
        {
            var item = Entities.Include("Wines")
                               .FirstOrDefault(c => c.Id_WineCatalog == catalog.Id_WineCatalog);

            if (item == null) return 0;

            var wineToRemove = item.Wines.FirstOrDefault(w => w.Id_Wine == wine.Id_Wine);
            if (wineToRemove == null) return 0;

            item.Wines.Remove(wineToRemove);

            if (saveChanges)
                return Context.SaveChanges();

            return 1;
        }

        public int AddWinesToCatalog(Wine wine, Catalog catalog, bool saveChanges = true)
        {

            var item = Entities.Include("Wines").FirstOrDefault(c => c.Id_WineCatalog == catalog.Id_WineCatalog);

            if (item != null)
            {
                item.Wines.Add(wine);
                if (saveChanges)
                {
                    SaveChanges();
                    return 1;
                }
            }

            return 0;

        }
    }
}