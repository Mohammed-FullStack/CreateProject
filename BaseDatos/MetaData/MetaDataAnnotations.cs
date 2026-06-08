using BaseDatos.BusinessLogic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseDatos.BusinessLogic.Excepciones;
using ValidationException = BaseDatos.BusinessLogic.Excepciones.ValidationException;
using BaseDatos.Repository;

namespace BaseDatos
{
   
    [MetadataType(typeof(ManagementExtended))]
    public partial class Managment
    {
        [Display(Name = "Inversor")]
        public string InversorName { get; set; }
        [Display(Name = "Project Manager")]
        public string ProjectManagerName { get; set; }
        [Display(Name = "Portfolio")]
        public string PortfolioName { get; set; }
        public string FeeTypeSelected { get; set; }
        public bool IsSelectedEuro { get; set; }

        //public decimal Fee { get; set; }

        //public decimal FeePorcentaje { get; set; }
        public void Validate()
        {
            ValidationException exception = new ValidationException("ERROR");
            try
            {
                if ((Fee == null || Fee == 0) && (FeePorcentaje == null || FeePorcentaje == 0))
                {
                    exception.AddMessage("Fee", "Al menos un Fee debe estar relleno");
                    exception.AddMessage("FeePorcentaje", "Al menos un Fee debe estar relleno");

                }
                if(FeeTypeSelected !="Euro" && FeeTypeSelected != "Porcentaje")
                {
                    exception.AddMessage("FeeTypeSelected", "Debes seleccionar Euro o Porcentaje");
                }
            }catch(Exception e)
            {
                exception.AddMessage("Exception", e.Message);
            }
            exception.ThrowIfErrors();
        }

        //       if (Fee !=null&& FeePorcentaje !=null)
        //{

        //}

        //@Html.ValidationMessageFor(model => model.FeePorcentaje, "", new { @class = "text-danger" })
    }
    [MetadataType(typeof(BoardingExtended))]
    public partial class Boarding
    {
        [Display(Name = "Inversor")]
        public string InversorName { get; set; }
        [Display(Name = "Project Manager")]
        public string ProjectManagerName { get; set; }
        [Display(Name = "Portfolio")]
        public string PortfolioName { get; set; }
    }
    [MetadataType(typeof(TarifaManagmentExtended))]
    public partial class TarifaManagment
    {
        [Display(Name = "Inversor")]
        public string InversorName { get; set; }
        [Display(Name = "Portfolio")]
        public string PortfolioName { get; set; }
        public string FeeTypeSelected { get; set; }
        public bool IsSelectedEuro { get; set; }


        public void Validate()
        {
            ValidationException exception = new ValidationException("ERROR");
            try
            {
                if ((Fee == null || Fee == 0) && (FeePorcentaje == null || FeePorcentaje == 0))
                {
                    exception.AddMessage("Fee", "Al menos un Fee debe estar relleno");
                    exception.AddMessage("FeePorcentaje", "Al menos un Fee debe estar relleno");

                }
            }
            catch (Exception e)
            {
                exception.AddMessage("Exception", e.Message);
            }
            exception.ThrowIfErrors();
        }

    }

    [MetadataType(typeof(Tarifa_Liquidation_ReoExtended))]
    public partial class Tarifa_Liquidation_Reo
    {
        public string FeeTypeSelected { get; set; }
        public bool IsSelectedEuro { get; set; }

        [Display(Name = "Inversor")]
        public string InversorName { get; set; }
        [Display(Name = "Project Manager")]
        public string ProjectManagerName { get; set; }
        [Display(Name = "Portfolio")]
        public string PortfolioName { get; set; }
    }
    [MetadataType(typeof(Tarifa_Liquidation_UnsecuredExtended))]
    public partial class Tarifa_Liquidation_Unsecured
    {
        [Display(Name = "Inversor")]
        public string InversorName { get; set; }
        [Display(Name = "Project Manager")]
        public string ProjectManagerName { get; set; }
        [Display(Name = "Portfolio")]
        public string PortfolioName { get; set; }
    }
    [MetadataType(typeof(LiquidationExtended))]
    public partial class Liquidation
    {
        public string FeeTypeSelected { get; set; }
        public bool IsSelectedEuro { get; set; }
        [Display(Name = "Inversor")]
        public string InversorName { get; set; }
        [Display(Name = "Project Manager")]
        public string ProjectManagerName { get; set; }
        [Display(Name = "Portfolio")]
        public string PortfolioName { get; set; }
    }
    [MetadataType(typeof(Tarifa_Liquidation_SecuredExtended))]
    public partial class Tarifa_Liquidation_Secured
    {
        public string FeeTypeSelected { get; set; }
        //  public bool IsSelectedEuro { get; set; }

        [Display(Name = "Inversor")]
        public string InversorName { get; set; }
        [Display(Name = "Project Manager")]
        public string ProjectManagerName { get; set; }
        [Display(Name = "Portfolio")]
        public string PortfolioName { get; set; }
    }

    [MetadataType(typeof(CatalogBoardingExtend))]
    public partial class Catalog_Boarding
    {
        [Display(Name = "Inversor")]
        public string InversorName { get; set; }
        [Display(Name = "Project Manager")]
        public string ProjectManagerName { get; set; }
        [Display(Name = "Portfolio")]
        public string PortfolioName { get; set; }
    }
    [MetadataType(typeof(SummaryExtended))]
    public partial class SP_GetSummaryFacturacion_Result
    {
        [Display(Name = "Inversor")]
        public string InversorName { get; set; }
        [Display(Name = "Project Manager")]
        public string ProjectManagerName { get; set; }
        [Display(Name = "Portfolio")]
        public string PortfolioName { get; set; }
    }

}
