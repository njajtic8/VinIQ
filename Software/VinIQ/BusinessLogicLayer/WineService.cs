using DataAccesLayer;
using DataAccesLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class WineService
    {
        WineRepository wineRepo = new WineRepository();


        public bool UpdateWine(Wine wine)
        {



            using (var wineRepo = new WineRepository())
            {
                var existing = wineRepo.GetAll().FirstOrDefault(e => e.Id_Wine == wine.Id_Wine);



                if (existing != null)
                {
                    existing.Name = wine.Name;
                    existing.Price = wine.Price;
                    existing.VintageYear = wine.VintageYear;
                    existing.Sort = wine.Sort;
                    return wineRepo.Update(existing) > 0;
                }
            }
            return false;
        }

        public bool AddWine(Wine wine)
        {
            using (var wineRepo = new WineRepository())
            {
                return wineRepo.Add(wine) > 0;
            }

        }

        public List<Wine> GetWines()
        {
            using (var wineRepo = new WineRepository())
            {
                return wineRepo.GetAll().ToList();
            }

        }

        public bool RemoveWine(Wine wine)
        {
            using (var wineRepo = new WineRepository())
            {
                return wineRepo.Remove(wine) > 0;
            }


        }
    }
}
