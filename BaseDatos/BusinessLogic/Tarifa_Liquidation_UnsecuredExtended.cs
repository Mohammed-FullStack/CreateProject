using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BusinessLogic
{
    public class Tarifa_Liquidation_UnsecuredExtended
    {
        [Required]
        [Display(Name = "Inversor")]
        public int IdInversor { get; set; }
        [Required]
        [Display(Name = "Portfolio")]
        public int IdPortfolio { get; set; }
        public string Reference { get; set; }
        public Nullable<decimal> Tramo1 { get; set; }
        public Nullable<decimal> Tramo2 { get; set; }
        public Nullable<decimal> Tramo3 { get; set; }
      
        public Nullable<decimal> TramoFee1 { get; set; }
        public Nullable<decimal> TramoFee2 { get; set; }
        public Nullable<decimal> TramoFee3 { get; set; }
        public Nullable<double> TramoFee4 { get; set; }

       
       // [Display(Name = "Resultado")]
        ////  [RegularExpression(@"^(\+|-)?(?:180(?:(?:\.0{1,6})?)|(?:[0-9]|[1-9][0-9]|1[0-7][0-9]|[0.9])(?:(?:\.[0-9]{1,6})?))$", ErrorMessage = "Error")]
        //[DisplayFormat(DataFormatString = "{0:C0}")]
        //[RegularExpression(@"^(((\d{1,3})(,\d{3})*)|(\d+))(.\d+)?$", ErrorMessage = "Error")]

        //public Nullable<decimal> Total { get; set; }
    }
}
