using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BusinessLogic
{
    public class LiquidationExtended
    {
        public int Id_Liquidation { get; set; }
        [Required]
        [Display(Name = "Inversor")]
        public int IdInversor { get; set; }
        [Required]
        [Display(Name = "Portfolio")]
        public int IdPortfolio { get; set; }
        [Required]
        [Display(Name = "Project Manager")]
        public int IdProjectManager { get; set; }
        [Required]
        [Display(Name = "Category")]
        public int idCategory { get; set; }
        [Required]
        [Display(Name = "Sub category")]
        public int IdSubCategory { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Display(Name = "Date")]
        public Nullable<System.DateTime> Date { get; set; }
        [Required]
        [Display(Name = "Invoice")]
        public string Invoice { get; set; }
       
        [Display(Name = "Periodicity")]
        public int IdPeriodicity { get; set; }
      
        [Display(Name = "Reference")]
        public string Reference { get; set; }
        [Required]
        [Display(Name = "Base")]
        public Nullable<decimal> Base { get; set; }
       
        [Display(Name = "Fee Percentage")]
        public Nullable<decimal> Fee { get; set; }
        [Display(Name = "Fee")]
        public Nullable<decimal> FeeEuro { get; set; }
        [Required]
        [Display(Name = "Total Amount")]
        public Nullable<decimal> TotalAmount { get; set; }
        //public int IdTarifa { get; set; }

    }
}
