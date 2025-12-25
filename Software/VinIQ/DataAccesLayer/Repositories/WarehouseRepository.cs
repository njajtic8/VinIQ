using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class WarehouseRepository : Repository<Warehouse>
    {
        public override int Update(Warehouse entity, bool saveChanges)
        {
            throw new NotImplementedException();
        }

        public WarehouseRepository() : base(new Database())
        {

        }


    }
}
