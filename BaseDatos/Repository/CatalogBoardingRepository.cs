using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Repository
{
    public class CatalogBoardingRepository : GenericRepository<Catalog_Boarding> 
    {
        private FacturacionEntities _FactContext;

        public CatalogBoardingRepository(DbContext contex) : base(contex)
        {
            _FactContext = contex as FacturacionEntities;
        }
    }
}
