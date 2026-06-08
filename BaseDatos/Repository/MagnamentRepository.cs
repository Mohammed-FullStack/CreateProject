using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Repository
{
   public class MagnamentRepository : GenericRepository<Managment>
    {
        private FacturacionEntities _facContext;

        public MagnamentRepository(DbContext context) : base(context)
        {
            _facContext = context as FacturacionEntities;
        }

        //public bool GuardarIdPOrtfoloi(Managment manag)
        //{
        //    var updateManag = _facContext.Managment.Find(manag.IdManagment);

        //    updateManag.IdPortfolio = manag.IdPortfolio;

        //    _facContext.GuardarChanges();

        //    return true;

        //}
    }
}
