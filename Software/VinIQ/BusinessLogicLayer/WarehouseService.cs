using DataAccesLayer;
using DataAccesLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogicLayer
{
    public class WarehouseService
    {
        
        public List<Warehouse> GetWarehouses()
        {
            using(var repo = new WarehouseRepository())
            {
                return repo.GetAll().ToList();
            }
        }

        public List<WarehouseItem> GetWinesInWarehouse(Warehouse warehouse)
        {
            using (var repo = new WarehouseRepository())
            {
                return repo.GetWinesFromWarehouse(warehouse).ToList();
            }

        }


        public bool UpdateQuantityOfWine(WarehouseItem warehouseItem)
        {
            using (var repo = new WarehouseRepository())
            {
                return repo.UpdateWineQuantity(warehouseItem, true) > 0;
            }

        }
    }
}
