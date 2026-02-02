using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class CatalogRepository : Repository<Catalog>
    {
        public override int Update(Catalog entity, bool saveChanges = true)
        {
            var existing = Entities.FirstOrDefault(e => e.Id_WineCatalog == entity.Id_WineCatalog);
            if (existing != null)
            {
                existing.Name = entity.Name;
                existing.Description = entity.Description;
            }
            if (saveChanges) SaveChanges();
            return 1;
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
            var item = Entities.Include("Wines").FirstOrDefault(c => c.Id_WineCatalog == catalog.Id_WineCatalog);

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
            var item = Entities.Include("Wines")
                               .FirstOrDefault(c => c.Id_WineCatalog == catalog.Id_WineCatalog);

            if (item == null)
                return 0;

            if (wine.Id_Wine == 0)
            {
                Context.Wines.Add(wine);
                Context.SaveChanges();
            }
            else
            {
                if (Context.Entry(wine).State == EntityState.Detached)
                    Context.Wines.Attach(wine);
            }

            if (item.Wines.Any(w => w.Id_Wine == wine.Id_Wine))
                throw new InvalidOperationException("Vino već postoji u katalogu.");

            item.Wines.Add(wine);

            if (saveChanges)
            {
                SaveChanges();
                return 1;
            }

            return 0;
        }

    }
}