using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccesLayer.Repositories
{
    public class CatalogRepository : Repository<Catalog>
    {
        public override int Update(Catalog entity, bool saveChanges)
        {
            throw new NotImplementedException();
        }

        public CatalogRepository() : base(new Database())
        {

        }
    }
}
