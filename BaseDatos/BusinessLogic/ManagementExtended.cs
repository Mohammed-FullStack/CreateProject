using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BusinessLogic
{
    public partial class ManagementExtended
    {


        public int IdManagment { get; set; }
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
        public int IdCategory { get; set; }
        [Required]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public System.DateTime Date { get; set; }
        [Required]
        public string Invoice { get; set; }
        [Required]
        [Display(Name = "Periodicity")]
        public int IdPeriodicity { get; set; }
        //[Required]
        //[Display(Name = "Tarifa")]
        //public int IdTarifa { get; set; }
        
           [Required]
        public decimal Base { get; set; }
     
        public decimal Fee { get; set; }
        [Display(Name = "Fee Percentage")]
        public decimal FeePorcentaje { get; set; }

        [Required]
        public string Reference { get; set; }




    }
}

