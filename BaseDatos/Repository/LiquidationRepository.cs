using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Repository
{
    public class LiquidationRepository : GenericRepository<Liquidation>
    {
        private FacturacionEntities _FactContext;
        public LiquidationRepository(DbContext context) : base(context)
        {
            _FactContext = context as FacturacionEntities;
        }
    }
}
