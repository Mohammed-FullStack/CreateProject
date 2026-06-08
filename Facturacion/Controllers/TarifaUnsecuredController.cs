using BaseDatos;
using BaseDatos.Model;
using BaseDatos.Model.Repocitory;
using BaseDatos.Repository;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace Facturacion.Controllers
{
    public class TarifaUnsecuredController : BaseController
    {
        private FacturacionEntities context;
        private TarifaUnsecuredRepository _tarifaUnsecuredRepository;

        
        
        private GenericRepository<Tarifa> _tarifaRepository;
        private GenericRepository<Liquidation> _LiquidationRepository;

        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;

        public TarifaUnsecuredController()
        {
            context = new FacturacionEntities();
            _tarifaUnsecuredRepository = new TarifaUnsecuredRepository(context);

      
            _tarifaRepository = new GenericRepository<Tarifa>(context);
            _LiquidationRepository = new GenericRepository<Liquidation>(context);

            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
         
        }

        public ActionResult ListTarifaUnsecured()
        {
            LoadMenu();
            try
            {
                //  DataVewBag();
                // var lista = _tarifaUnsecuredRepository.Get().ToList();

                var tarifaunsecured = _tarifaUnsecuredRepository.Get().ToList();

                foreach (var tarifunsd in tarifaunsecured)
                {
                   tarifunsd.InversorName = _repositoryCompanies.Get().Where(c => c.idCompany == tarifunsd.IdInversor).SingleOrDefault().businessName;
                   tarifunsd.PortfolioName = _portfoliosrepository.Get().Where(p => p.idPortfolio == tarifunsd.IdPortfolio).SingleOrDefault().name;
                   
                }
                return View(tarifaunsecured);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        [HttpGet]
        public ActionResult AddTarifaUnsecured()
        {
            var tarifa_Unsegured = new Tarifa_Liquidation_Unsecured();

           
            DataVewBag(tarifa_Unsegured);
            LoadMenu();
            return View();
        }
        [HttpPost]
        public ActionResult AddTarifaUnsecured(Tarifa_Liquidation_Unsecured liquidation_Unsecured)
        {
            LoadMenu();
            try
            {
                ViewBag.Success = false;
                DataVewBag(liquidation_Unsecured);
                if (ModelState.IsValid)
                {
                    var isExist = Exist( liquidation_Unsecured.IdInversor,liquidation_Unsecured.IdPortfolio, liquidation_Unsecured.Reference, liquidation_Unsecured.IdTarifa);
                    if (isExist)
                    {
                        ViewBag.Message = "Existe este registro";
                    }
                    else
                    {
                        _tarifaUnsecuredRepository.Insert(liquidation_Unsecured);
                        ModelState.Clear();
                        ViewBag.Message = "Tatifa Unsegured Ha Guardado Correctamente";
                        ViewBag.Success = true;

                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View(liquidation_Unsecured);
        }
        [HttpGet]
        public ActionResult EditTarifaUnsecured(int id = 0)
        {
            LoadMenu();
            try
            {
              
                var GetId = _tarifaUnsecuredRepository.GetByID(id);
                DataVewBag(GetId);
                return View(GetId);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        [HttpPost]
        public ActionResult EditTarifaUnsecured(Tarifa_Liquidation_Unsecured liquidation_Unsecured)
        {
            LoadMenu();
            DataVewBag(liquidation_Unsecured);
            try
            {
                ViewBag.Success = false;

                if (ModelState.IsValid)
                {

                    var tarifaDbs = _tarifaRepository.GetByID(liquidation_Unsecured.IdTarifa);
                    tarifaDbs.TarifaName = liquidation_Unsecured.Tarifa.TarifaName;
                    _tarifaRepository.Update(tarifaDbs);

                    var model = _tarifaUnsecuredRepository.GetByID(liquidation_Unsecured.Id_Tarifa_Liquidation_Unsecured);
                    model.IdInversor = liquidation_Unsecured.IdInversor;

                     _tarifaUnsecuredRepository.Update(model);

                    ViewBag.Message = "Tatifa Unsegured Ha Actualizado Correctamente";
                    ViewBag.Success = true;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
       
            return View(liquidation_Unsecured);
        }
        public ActionResult Deletes(int id = 0)
        {
            var tarifaUNSECURED = _tarifaUnsecuredRepository.GetByID(id);
            _tarifaUnsecuredRepository.Delete(tarifaUNSECURED);
            bool success = true;


            return Json(new { success = success }, JsonRequestBehavior.AllowGet);


        }
        // GET: TarifaUnsecured
        public ActionResult Index()
        {
            return View();
        }
      
        private bool Exist(int IdInversor, int Idportfolio, string refernce, int tarifa)
        {
            var retu = _tarifaUnsecuredRepository.Get().Where(x => x.IdInversor == IdInversor && x.IdPortfolio == Idportfolio && x.Reference == refernce && x.IdTarifa == tarifa).Count() > 0;
            return retu;
        }
        private void DataVewBag(Tarifa_Liquidation_Unsecured tarifa_Liquidation)
        {

             tarifa_Liquidation = tarifa_Liquidation ?? new Tarifa_Liquidation_Unsecured();

            var inversorSelected = tarifa_Liquidation.IdInversor;
            var portfolioSelected = tarifa_Liquidation.IdPortfolio;

            var Owner = _ownersrepository.Get().Select(p => p.idCompany).Distinct().ToList();
            var companies = _repositoryCompanies.Get().Where(x => Owner.Contains(x.idCompany));
            var Owner1 = _ownersrepository.Get().Where(x => x.idCompany == inversorSelected).Select(s => s.idPortfolio).ToList();


            List<Expression<Func<CM_CoM_Companies, bool>>> whereClauseOwners = new List<Expression<Func<CM_CoM_Companies, bool>>> { o => companies.Select(c => c.idCompany).Contains(o.idCompany) };
            ViewBag.ListInversores = new SelectListHelperForRepositoryKepler<CM_CoM_Companies>("idCompany", "businessName").GenericSelectList(_repositoryCompanies, whereClauseOwners, tarifa_Liquidation.IdInversor);

            List<Expression<Func<PM_Portfolios, bool>>> whereClausePortfolio = new List<Expression<Func<PM_Portfolios, bool>>> { o => Owner1.Contains(o.idPortfolio) };
            ViewBag.ListPortfolios = new SelectListHelperForRepositoryKepler<PM_Portfolios>("IdPortfolio", "name", "name", "idCompany").GenericSelectList(_portfoliosrepository, whereClausePortfolio, tarifa_Liquidation.IdPortfolio);


         
        }
    }
}