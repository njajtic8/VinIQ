using DataAccesLayer;
using DataAccesLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class CatalogService
    {

        public List<Catalog> GetCatalogs()
        {
            using (var catalogRepository = new CatalogRepository())
            {

                var catalogs = catalogRepository.GetAll().ToList();
                return catalogs;
            }
        }

        public int RemoveCatalog(Catalog catalog)
        {
            using (var catalogRepository = new CatalogRepository())
            {

                return catalogRepository.Remove(catalog);
            }
        }

        public bool RemoveWineFromCatalog(Wine wine, Catalog catalog)
        {
            using (var catalogRepository = new CatalogRepository())
            {



                return catalogRepository.RemoveFromCatalog(catalog, wine) > 0;   
              }

        }

        public List<Wine> GetAllWinesFromCatalog(int catalogID)
        {
            using (var catalogRepository = new CatalogRepository())
            {

                var WinesInCatalog = catalogRepository.GetWines(catalogID);
                return WinesInCatalog.ToList();

            }

        }

        public bool AddWineIntoCatalog(Wine wine, Catalog catalog)
        {
            using (var catalogRepository = new CatalogRepository())
            {

                var WinesInCatalog = catalogRepository.AddWinesToCatalog(wine, catalog);
                return WinesInCatalog == 1;

            }
        }

        public int AddCatalog(Catalog catalog) {
            using (var catalogRepository = new CatalogRepository())
            {
                return catalogRepository.Add(catalog);

            }
        }

        public int UpdateCatalog(Catalog catalog)
        {
            using (var catalogRepository = new CatalogRepository())
            {
                return catalogRepository.Update(catalog);

            }
        }


    }
}
