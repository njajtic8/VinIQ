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
        public List<Wine> GetWines()
        {
            using(var wineRepo = new WineRepository())
            {
                var wines = wineRepo.GetAll().GroupBy(w => w.Name).Select(w => w.FirstOrDefault());
                return wines.ToList();
            }
        }

        public bool UpdateWine(Wine wine)
        {

            using (var wineRepo = new WineRepository())
            {
                return wineRepo.Update(wine) > 0;
            }
        }

       

    }
}
