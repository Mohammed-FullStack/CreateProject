using BaseDatos.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BaseDatos.BusinessLogic
{
    public partial class BoardingExtended 
    {
        public int IdBoarding { get; set; }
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
        [Display(Name = "Periodicity")]
        public int IdPeriodicity { get; set; }

        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> Date { get; set; }
        public string Invoice { get; set; }
        [Required]
        [Display(Name = "Total Amount")]
        public Nullable<int> TotalAmount { get; set; }

      

    }
}