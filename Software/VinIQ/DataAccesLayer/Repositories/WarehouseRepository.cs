using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class WarehouseRepository : Repository<Warehouse>
    {

        public WarehouseRepository() : base(new Database())
        {

        }
        public override int Update(Warehouse entity, bool saveChanges = true)
        {
            var existing = Entities.Find(entity.Id_Warehouse);
            if (existing == null) return 0;

            existing.Name = entity.Name;
            existing.Adress = entity.Adress;

            if (saveChanges) SaveChanges(); return 1;
        }

    

        public IQueryable<WarehouseItem> GetWinesFromWarehouse(Warehouse warehouse)
        {
            var sql = from e in Context.WarehouseItems.Include("Wine").Include("Warehouse")
                      where e.Warehouse_ID == warehouse.Id_Warehouse


                      select e;

            return sql;

        }

        public int UpdateWineQuantity(WarehouseItem warehouseItem, bool saveChanges = true)
        {
            var existing = Context.WarehouseItems.Find(warehouseItem.Warehouse_ID, warehouseItem.Wine_ID);
            if (existing != null)
            {
                existing.Quantity = warehouseItem.Quantity;
                if (saveChanges) SaveChanges();
                return 1;

            }
            return 0;

        }

        public int AddNewWine(Warehouse warehouse, Wine wine, int quantity, bool saveChanges = true)
        {
             var existing = Context.WarehouseItems.Find(warehouse.Id_Warehouse, wine.Id_Wine);

            if (existing != null)
            {
                

                 existing.Quantity += quantity;
                if (saveChanges) SaveChanges();
                return 1;
            }

             var newWarehouseItem = new WarehouseItem
            {
                Warehouse_ID = warehouse.Id_Warehouse,
                Wine_ID = wine.Id_Wine,
                Quantity = quantity
            };

            Context.WarehouseItems.Add(newWarehouseItem);

            if (saveChanges)
            {
                SaveChanges();
                return 1;
            }

            return 0;
        }

        public int RemoveFromWarehouse(Warehouse warehouse, Wine wine, bool saveChanges = true)
        {
            var existing = Context.WarehouseItems.Find(warehouse.Id_Warehouse, wine.Id_Wine);

            if (existing != null)
            {

                Context.WarehouseItems.Remove(existing);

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
