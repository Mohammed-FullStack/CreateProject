using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BusinessLogic
{
  public partial  class TarifaManagmentExtended
    {
      
   
        //[Required]
        //[Display(Name = "Tarifa")]
        //public int IdTarifa { get; set; }

        public Nullable<decimal> Base { get; set; }
        [DisplayFormat(DataFormatString = "{0:n3}", ApplyFormatInEditMode = true)]
        
        [Display(Name = "Fee")]
        public Nullable<decimal> Fee { get; set; }
        [Required]
        public int IdTarifa { get; set; }
        
        [Display(Name = "Fee Percentage")]
        public Nullable<decimal> FeePorcentaje { get; set; }
        [Required]
        [Display(Name = "Reference")]
        public string Reference { get; set; }
    

       
    }
}
