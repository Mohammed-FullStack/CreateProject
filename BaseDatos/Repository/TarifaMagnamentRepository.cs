using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Repository
{
   public  class TarifaMagnamentRepository : GenericRepository<TarifaManagment>
    {
        private FacturacionEntities _facContext;
        public TarifaMagnamentRepository(DbContext context) : base(context)
        {
            _facContext = context as FacturacionEntities;
        }
    }
}
