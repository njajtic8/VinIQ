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
                return wineRepo.Update(wine) > 0;
            }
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
