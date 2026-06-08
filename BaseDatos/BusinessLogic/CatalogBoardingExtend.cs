using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.BusinessLogic
{
    public partial class CatalogBoardingExtend
    {

        [Required]
        [Display(Name = "Catalog")]
        public int IdCatalog { get; set; }

        [Required]
        [Display(Name = "Inversor")]
        public int IdInversor { get; set; }

        [Required]
        [Display(Name = "Portfolio")]
        public Nullable<int> IdPortfolio { get; set; }

        [Required]
        [Display(Name = "Project Manager")]
        public int IdProjectManager { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int idCategory { get; set; }

        [Required]
        [Display(Name = "Periodicity")]
        public int IdPeriodicity { get; set; }



    }
}
