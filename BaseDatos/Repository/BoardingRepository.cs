using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Repository
{
    public class BoardingRepository : GenericRepository<Boarding>
    {
        private FacturacionEntities _FactContext;
        public BoardingRepository(DbContext context) : base(context)
        {
            _FactContext = context as FacturacionEntities;
        }
      
    }
}
