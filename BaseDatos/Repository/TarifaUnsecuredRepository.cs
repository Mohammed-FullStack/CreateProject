using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Repository
{
   public class TarifaUnsecuredRepository : GenericRepository<Tarifa_Liquidation_Unsecured>
    {
        private FacturacionEntities _FactContext;
        public TarifaUnsecuredRepository(DbContext context) : base(context)
        {
            _FactContext = context as FacturacionEntities;
        }
    }
}
