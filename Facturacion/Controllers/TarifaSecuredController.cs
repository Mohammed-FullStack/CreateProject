using BaseDatos;
using BaseDatos.Model;
using BaseDatos.Model.Repocitory;
using BaseDatos.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace Facturacion.Controllers
{
    public class TarifaSecuredController : BaseController
    {
        private TarifaSecuredRepository _tarifaSecuredRepository;

        private GenericRepository<Inversores> _inversorRepository;
        private GenericRepository<Sub_Categogy> _subCatalogrepository;
        private GenericRepository<PortFolios> _portFoliosrepository;
        private GenericRepository<Tarifa> _tarifarepository;

        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        private GenericRepositoryKepler<UM_Users> _repositoryUsers;
        private GenericRepositoryKepler<PM_Teams> _repositoryTeams;

        public TarifaSecuredController()
        {
            _tarifaSecuredRepository = new TarifaSecuredRepository(new FacturacionEntities());

            _inversorRepository = new GenericRepository<Inversores>(new FacturacionEntities());
            _subCatalogrepository = new GenericRepository<Sub_Categogy>(new FacturacionEntities());
            _portFoliosrepository = new GenericRepository<PortFolios>(new FacturacionEntities());
            _tarifarepository = new GenericRepository<Tarifa>(new FacturacionEntities());

            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
            _repositoryUsers = new GenericRepositoryKepler<UM_Users>(new keplerEntities());
            _repositoryTeams = new GenericRepositoryKepler<PM_Teams>(new keplerEntities());
        }

        public ActionResult ListTarifaSecured()
        {
            var tarifa_Secured = new Tarifa_Liquidation_Secured();
            DataVewBag(tarifa_Secured);
            LoadMenu();

            var tarifasecured = _tarifaSecuredRepository.Get().ToList();

            foreach (var tarisecud in tarifasecured)
            {
                tarisecud.InversorName = _repositoryCompanies.Get().Where(c => c.idCompany == tarisecud.IdInversor).SingleOrDefault().businessName;
                tarisecud.PortfolioName = _portfoliosrepository.Get().Where(p => p.idPortfolio == tarisecud.IdPortfolio).SingleOrDefault().name;
                
            }
           // var lista = _tarifaSecuredRepository.Get().ToList();
            return View(tarifasecured);
        }
        [HttpGet]
        public ActionResult AddTarifaSecured()
        {
            var tarifa_Secured = new Tarifa_Liquidation_Secured();
            DataVewBag(tarifa_Secured);
            LoadMenu();
            return View();
        }
        [HttpPost]
        public ActionResult AddTarifaSecured(Tarifa_Liquidation_Secured tarifa_Liquidation)
        {
            LoadMenu();
            DataVewBag(tarifa_Liquidation);
            try
            {
            
           
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    var isExist = Exist(tarifa_Liquidation.IdInversor, tarifa_Liquidation.IdPortfolio ,  tarifa_Liquidation.IdSubCategory, tarifa_Liquidation.IdTarifa);
                    if (isExist)
                    {
                        ViewBag.Message = "Existe este registro";
                    }
                    else
                    {
                        _tarifaSecuredRepository.Insert(tarifa_Liquidation);
                        ModelState.Clear();
                        ViewBag.Message = "Tatifa Segured Ha Guardado Correctamente";
                        ViewBag.Success = true;

                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View(tarifa_Liquidation);
        }
        [HttpGet]

        public ActionResult EditTarifaSecured(int id = 0)
        {
            LoadMenu();
            try
            {
          
                var gettarifaid = _tarifaSecuredRepository.GetByID(id);
                DataVewBag(gettarifaid);
                //    gettarifaid.IsSelectedEuro = (gettarifaid.FeeEuro != null && gettarifaid.FeeEuro != 0);
                return View(gettarifaid);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        [HttpPost]

        public ActionResult EditTarifaSecured(Tarifa_Liquidation_Secured tarifa_Liquidation)
        {
            LoadMenu();
            DataVewBag(tarifa_Liquidation);
            try
            {
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    var tarifaDb = _tarifarepository.GetByID(tarifa_Liquidation.IdTarifa);
                    tarifaDb.TarifaName = tarifa_Liquidation.Tarifa.TarifaName;

                    _tarifarepository.Update(tarifaDb);

                    _tarifaSecuredRepository.Update(tarifa_Liquidation);

                    ViewBag.Message = "TarifaSegured Ha Actualizado Correctamente";
                    ViewBag.Success = true;
                }
                return View(tarifa_Liquidation);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        // GET: TarifaSecured
        public ActionResult Index()
        {
            return View();
        }
     
        public ActionResult Deletes(int id = 0)
        {
            var tarifaSECURED = _tarifaSecuredRepository.GetByID(id);
            _tarifaSecuredRepository.Delete(tarifaSECURED);
            bool success = true;


            return Json(new { success = success }, JsonRequestBehavior.AllowGet);


        }
        private bool Exist(int IdInversor, int Idportfolio, int IdCatalog, int tarifa)
        {
            var retu = _tarifaSecuredRepository.Get().Where(x => x.IdInversor == IdInversor && x.IdPortfolio == Idportfolio && x.IdSubCategory == IdCatalog && x.IdTarifa == tarifa).Count() > 0;
            return retu;
        }
        private void DataVewBag(Tarifa_Liquidation_Secured tarifa_Liquidation)
        {

            if (tarifa_Liquidation == null) { tarifa_Liquidation = new Tarifa_Liquidation_Secured(); }
            var inversorSelected = tarifa_Liquidation.IdInversor;
            var portfolioSelected = tarifa_Liquidation.IdPortfolio;

            var Owner = _ownersrepository.Get().Select(p => p.idCompany).Distinct().ToList();
            var companies = _repositoryCompanies.Get().Where(x => Owner.Contains(x.idCompany));
            var Owner1 = _ownersrepository.Get().Where(x => x.idCompany == inversorSelected).Select(s => s.idPortfolio).ToList();


            List<Expression<Func<CM_CoM_Companies, bool>>> whereClauseOwners = new List<Expression<Func<CM_CoM_Companies, bool>>> { o => companies.Select(c => c.idCompany).Contains(o.idCompany) };
            ViewBag.ListInversores = new SelectListHelperForRepositoryKepler<CM_CoM_Companies>("idCompany", "businessName").GenericSelectList(_repositoryCompanies, whereClauseOwners, tarifa_Liquidation.IdInversor);

            List<Expression<Func<PM_Portfolios, bool>>> whereClausePortfolio = new List<Expression<Func<PM_Portfolios, bool>>> { o => Owner1.Contains(o.idPortfolio) };
            ViewBag.ListPortfolios = new SelectListHelperForRepositoryKepler<PM_Portfolios>("IdPortfolio", "name", "name", "idCompany").GenericSelectList(_portfoliosrepository, whereClausePortfolio, tarifa_Liquidation.IdPortfolio);

            ViewBag.SubCategory = new SelectList(_subCatalogrepository.Get().ToList(), "Id_Sub_Category", "Name");
           

        }
    }
}