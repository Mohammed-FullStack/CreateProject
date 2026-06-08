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
    public class TarifaReoController : BaseController
    {
        private TarifaReoRepository _tarifaReoRepository;
        private GenericRepository<Inversores> _inversorRepository;
        //private GenericRepository<ProjectManagers> _projectManagersrepository;
        private GenericRepository<Tarifa> _tarifasrepository;
        //private GenericRepository<Periodicitys> _periodicitysrepository;
        private GenericRepository<PortFolios> _portFoliosrepository;

        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        private GenericRepositoryKepler<UM_Users> _repositoryUsers;
        private GenericRepositoryKepler<PM_Teams> _repositoryTeams;

        public TarifaReoController()
        {
            _tarifaReoRepository = new TarifaReoRepository(new FacturacionEntities());
            _inversorRepository = new GenericRepository<Inversores>(new FacturacionEntities());
            //_projectManagersrepository = new GenericRepository<ProjectManagers>(new FacturacionEntities());
            _tarifasrepository = new GenericRepository<Tarifa>(new FacturacionEntities());
            //_periodicitysrepository = new GenericRepository<Periodicitys>(new FacturacionEntities());
            _portFoliosrepository = new GenericRepository<PortFolios>(new FacturacionEntities());

            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
            _repositoryUsers = new GenericRepositoryKepler<UM_Users>(new keplerEntities());
            _repositoryTeams = new GenericRepositoryKepler<PM_Teams>(new keplerEntities());
        }
        public ActionResult IndexTarifaReo()
        {
            try
            {
                LoadMenu();
                // var lista = _tarifaReoRepository.Get().ToList();

                var trifareo = _tarifaReoRepository.Get().ToList();

                foreach (var reo in trifareo)
                {
                    reo.InversorName = _repositoryCompanies.Get().Where(c => c.idCompany == reo.IdInversor).SingleOrDefault().businessName;
                    reo.PortfolioName = _portfoliosrepository.Get().Where(p => p.idPortfolio == reo.IdPortfolio).SingleOrDefault().name;
                   
                }
                return View(trifareo);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        [HttpGet]
        public ActionResult AddTarifaReo()
        {
            LoadMenu();
            var reo = new Tarifa_Liquidation_Reo();
            LoadViewBag(reo);

            return View();
        }
        [HttpPost]
        public ActionResult AddTarifaReo(Tarifa_Liquidation_Reo tarifa_)
        {
            LoadMenu();
            LoadViewBag(tarifa_);
            try
            {
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    var isExist = Exist(tarifa_.IdPortfolio , tarifa_.IdInversor, tarifa_.IdTarifa);
                    if (isExist)
                    {
                        ViewBag.Message = "Existe Este registro";
                    }
                    else
                    {
                        if (tarifa_ != null)
                        {
                            _tarifaReoRepository.Insert(tarifa_);
                            ModelState.Clear();
                            ViewBag.Message = "Tatifa Reo Guardado Correctamente";
                            ViewBag.Success = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View(tarifa_);
        }
        [HttpGet]
        public ActionResult EditTarifaReo(int id = 0)
        {
            try
            {
                LoadMenu();
                
                var getid = _tarifaReoRepository.GetByID(id);
                getid.IsSelectedEuro = (getid.FeeEuro != null && getid.FeeEuro != 0);
                LoadViewBag(getid);
                return View(getid);
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        [HttpPost]
        public ActionResult EditTarifaReo(Tarifa_Liquidation_Reo tarifa_Liquidation)
        {
            LoadMenu();
            LoadViewBag(tarifa_Liquidation);
            try
            {
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    try
                    {
                        var tarifaDb = _tarifasrepository.GetByID(tarifa_Liquidation.IdTarifa);
                        tarifaDb.TarifaName = tarifa_Liquidation.Tarifa.TarifaName;
                        _tarifasrepository.Update(tarifaDb);
                        _tarifaReoRepository.Update(tarifa_Liquidation);
                        ViewBag.Message = "Tatifa Reo Ha Actualizado Correctamente";
                        ViewBag.Success = true;

                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
          
          
          
            return View(tarifa_Liquidation);
        }
      
     
        // GET: TarifaReo
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Deletes(int id = 0)
        {
            var tarifaREO = _tarifaReoRepository.GetByID(id);
            _tarifaReoRepository.Delete(tarifaREO);
            bool success = true;


            return Json(new { success = success }, JsonRequestBehavior.AllowGet);


        }
        private bool Exist(int IdInversor, int Idportfolio, int Tarifa)
        {
            var retu = _tarifaReoRepository.Get().Where(x => x.IdInversor == IdInversor && x.IdPortfolio == Idportfolio && x.IdTarifa == Tarifa).Count() > 0;
            return retu;
        }
        private void LoadViewBag(Tarifa_Liquidation_Reo tarifa_Liquidation)
        {

            if (tarifa_Liquidation == null) { tarifa_Liquidation = new Tarifa_Liquidation_Reo(); }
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