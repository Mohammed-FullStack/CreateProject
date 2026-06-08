using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BusinessLogic
{
    public class ProjectManagersExtended
    {
        public int IdProjectManager { get; set; }
        [Display(Name = "Project Manager")]
        public string ProjectManager { get; set; }
    }
}
