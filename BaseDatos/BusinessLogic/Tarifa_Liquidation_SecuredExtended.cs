using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BusinessLogic
{
   public partial class Tarifa_Liquidation_SecuredExtended
    {

        
        [Required]
        [Display(Name = "Inversor")]
        public int IdInversor { get; set; }
        [Required]
        [Display(Name = "Portfolio")]
        public int IdPortfolio { get; set; }
        [Required]
        [Display(Name = "Sub Category")]
        public int IdSubCategory { get; set; }
        [Required]
        [Display(Name = "Tarifa")]
        public int IdTarifa { get; set; }
        [Required]
        [Display(Name = "Reference")]
        public string Reference { get; set; }
       
        [Display(Name = "Fee Percentage")]
        public Nullable<decimal> Fee { get; set; }
     
        [Display(Name = "Fee ")]
        public Nullable<decimal> FeeEuro { get; set; }
    }
}
