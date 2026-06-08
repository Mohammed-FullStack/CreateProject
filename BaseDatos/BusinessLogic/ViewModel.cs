using BaseDatos.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BusinessLogic
{
  public  class ViewModel
    {
        public PM_Owners  pM_Owners { get; set; }
        public Boarding  boarding { get; set; }
        public  CM_CoM_Companies cM_CoM_Companies { get; set; }
    }
}
