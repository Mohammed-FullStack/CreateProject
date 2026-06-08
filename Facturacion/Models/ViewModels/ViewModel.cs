using BaseDatos;
using BaseDatos.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Facturacion.Models.ViewModels
{
  public  class ViewModel
    {
        public PM_Owners  pM_Owners { get; set; }
        public List<Boarding>  boarding { get; set; } = new List<Boarding>();
        public List<CM_CoM_Companies> cM_CoM_Companies { get; set; } = new List<CM_CoM_Companies>();

        public List<UM_Users> Users { get; set; } = new List<UM_Users>();
    }
}
