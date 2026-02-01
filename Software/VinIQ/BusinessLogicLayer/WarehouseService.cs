using DataAccesLayer;
using DataAccesLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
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

        public bool AddNewWarehouse(Warehouse warehouse) {
            using (var repo = new WarehouseRepository())
            {
                return repo.Add(warehouse) > 0;
            }        
        }

        public bool RemoveWarehouse(Warehouse warehouse)
        {
            using (var warehouseRepo = new WarehouseRepository())
            {
                return warehouseRepo.Remove(warehouse) > 0;
            }


        }

        public bool UpdateWarehouse(Warehouse warehouse){
            using (var warehouseRepo = new WarehouseRepository())
            {
                return warehouseRepo.Update(warehouse) > 0;
            }
        }

        public bool AddNewWineIntoWarehouse(Warehouse warehouse, Wine wine, int quantity)
        {

            using (var warehouseRepo = new WarehouseRepository())
            {
                return warehouseRepo.AddNewWine(warehouse, wine, quantity) > 0;
            }
        }

        public bool RemoveWineFromWarehouse(Warehouse warehouse, Wine wine)
        {

            using (var warehouseRepo = new WarehouseRepository())
            {
                return warehouseRepo.RemoveFromWarehouse(warehouse, wine) > 0;
            }
        }


    }
}
