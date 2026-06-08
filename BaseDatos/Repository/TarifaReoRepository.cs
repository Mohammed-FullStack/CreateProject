using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Repository
{
    public class TarifaReoRepository : GenericRepository<Tarifa_Liquidation_Reo>
    {
        private FacturacionEntities _FactContext;
        public TarifaReoRepository(DbContext context) : base(context)
        {
            _FactContext = context as FacturacionEntities;
        }
    }
}
