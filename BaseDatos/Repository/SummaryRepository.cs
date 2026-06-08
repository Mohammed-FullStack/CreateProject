using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.Data.Entity.Core.Objects;

namespace BaseDatos.Repository
{
    public class SummaryRepository 
    {
        private FacturacionEntities _factContext;

        public SummaryRepository() 
        {
            _factContext = new FacturacionEntities();
        }

        public List<SP_GetSummaryFacturacion_Result> Get()
        {
            return _factContext.SP_GetSummaryFacturacion().ToList();
        }

        // si hubiera mas procedimientos hacer los gets aqui geet summary get tal y asi 
    }
}
