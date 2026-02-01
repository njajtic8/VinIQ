using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class WarehouseRepository : Repository<Warehouse>
    {
        public override int Update(Warehouse entity, bool saveChanges = true)
        {
            var existing = Entities.Find(entity.Id_Warehouse);
            if (existing == null) return 0;

            existing.Name = entity.Name;
            existing.Adress = entity.Adress;

            if (saveChanges) SaveChanges(); return 1;
        }

        public WarehouseRepository() : base(new Database())
        {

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
    }
}
