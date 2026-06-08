using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BusinessLogic
{
    public partial class SummaryExtended

    {
        [Required]
        [Display(Name = "Inversor")]
        public int IdInversor { get; set; }
        [Required]
        [Display(Name = "Portfolio")]
        public Nullable<int> IdPortfolio { get; set; }
        [Required]
        [Display(Name = "Project Manager")]
        public int IdProjectManager { get; set; }
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> Date { get; set; }
        public string Concepto { get; set; }
        public string Periodicity { get; set; }
        [Required]
        [Display(Name = "Invoice")]
        public Nullable<int> invoice { get; set; }
        [Required]
        [Display(Name = "Total Amount")]
        public Nullable<decimal> totalAmount { get; set; }
        public decimal SECURED { get; set; }
        public decimal REO { get; set; }
        public decimal UNSECURED { get; set; }

 
     
   
    }
}
