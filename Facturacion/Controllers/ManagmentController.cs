using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Negocio.Models;
using BaseDatos.Repository;
using BaseDatos;
using BaseDatos.BusinessLogic.Excepciones;
using System.Linq.Expressions;
using BaseDatos.Model.Repocitory;
using BaseDatos.Model;

namespace Facturacion.Controllers
{
    public class ManagmentController : BaseController
    {

        private MagnamentRepository _manageRepository;
        private GenericRepository<Inversores> _inversorRepository;
        private GenericRepository<ProjectManagers> _projectManagersrepository;
        private GenericRepository<Tarifa> _tarifasrepository;
        private GenericRepository<Periodicitys> _periodicitysrepository;
        private GenericRepository<PortFolios> _portFoliosrepository;
        private GenericRepository<Categorys> _categorysrepository;
        private TarifaMagnamentRepository _tarifaManagmentRepository;
        private FacturacionEntities context;
     
        private GenericRepository<Tarifa_Liquidation_Secured> _tarifasecuredrepository;
        private GenericRepository<Tarifa_Liquidation_Reo> _tarifareorepository;
        private GenericRepository<Tarifa_Liquidation_Unsecured> _tarifaunsecuredrepository;
        private GenericRepository<TarifaManagment> _tarifamangmentrepository;

        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        private GenericRepositoryKepler<UM_Users> _repositoryUsers;
        private GenericRepositoryKepler<PM_Teams> _repositoryTeams;
        public ManagmentController()
        {
            context = new FacturacionEntities();
            _manageRepository = new MagnamentRepository(new FacturacionEntities());
            _inversorRepository = new GenericRepository<Inversores>(new FacturacionEntities());
            _projectManagersrepository = new GenericRepository<ProjectManagers>(new FacturacionEntities());
            _tarifasrepository = new GenericRepository<Tarifa>(new FacturacionEntities());
            _periodicitysrepository = new GenericRepository<Periodicitys>(new FacturacionEntities());
            _portFoliosrepository = new GenericRepository<PortFolios>(new FacturacionEntities());
            _categorysrepository = new GenericRepository<Categorys>(new FacturacionEntities());
            _tarifaManagmentRepository = new TarifaMagnamentRepository(new FacturacionEntities());

            _tarifasecuredrepository = new GenericRepository<Tarifa_Liquidation_Secured>(context);
            _tarifareorepository = new GenericRepository<Tarifa_Liquidation_Reo>(context);
            _tarifaunsecuredrepository = new GenericRepository<Tarifa_Liquidation_Unsecured>(context);
            _tarifamangmentrepository = new GenericRepository<TarifaManagment>(context);

            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
            _repositoryUsers = new GenericRepositoryKepler<UM_Users>(new keplerEntities());
            _repositoryTeams = new GenericRepositoryKepler<PM_Teams>(new keplerEntities());
        }

        // GET: Managment
        public ActionResult Indexs()
        {
            LoadMenu();
            var magmt = _manageRepository.Get().ToList();

            foreach (var mng in magmt)
            {
               mng.InversorName = _repositoryCompanies.Get().Where(c => c.idCompany == mng.IdInversor).SingleOrDefault().businessName;
               mng.PortfolioName = _portfoliosrepository.Get().Where(p => p.idPortfolio == mng.IdPortfolio).SingleOrDefault().name;
               mng.ProjectManagerName = _repositoryUsers.Get().Where(m => m.idUser == mng.IdProjectManager).Select(u => (u.name + " " + u.lastname1 + " " + u.lastname2)).SingleOrDefault();
            }


        


            return View(magmt);
        }




      

        [HttpGet]
        public JsonResult ObtenerBaseFees(Managment mangt)
        {
            // ANTES ESTABA ESTE PERO COMO BORRE TARIFA HAY QUE HACERLO DE NUEVO
            //var tarifaManagement = _tarifaManagmentRepository.Get().Where(t => t.IdPorfolio == idPortfolio && t.IdTarifa == idTarifa && t.IdInversor == idInversor && t.IdCategory == idCategory).SingleOrDefault();
            var tarifaManagement = _tarifaManagmentRepository.Get().Where(t => t.IdInversor == mangt.IdInversor && t.IdPortfolio == mangt.IdPortfolio && t.IdCategory == mangt.IdCategory &&  t.IdTarifa == mangt.IdTarifa ).SingleOrDefault();
            decimal? _base = 0;
            decimal? _fee = 0;
            decimal? _feePorcentaje = 0;
            string _reference = "";
            decimal? _totalAmmount = 0;

            if (tarifaManagement != null)
            {
                if (tarifaManagement.Fee != null)
                {
                    _fee = tarifaManagement.Fee;

                    _reference = tarifaManagement.Reference;
                    var mangtBase = mangt.Base != 0 ? mangt.Base : tarifaManagement.Base;
                    _base = mangtBase;
                    var fee1 = tarifaManagement.Fee;
                    //var total = mangtBase * fee1;
                    _totalAmmount = fee1;
                }
                else
                {
                    _feePorcentaje = tarifaManagement.FeePorcentaje;
                    _reference = tarifaManagement.Reference;
                    var mangtBase = mangt.Base != 0 ? mangt.Base : tarifaManagement.Base;
                    var feeporcentaje = tarifaManagement.FeePorcentaje;
                    var total1 = mangtBase * feeporcentaje / 100;
                    _base = mangtBase;
                    _totalAmmount = total1;
                }  
            }
            return Json(new { Base = _base, Fee = _fee, FeePorcentaje = _feePorcentaje, Reference = _reference ,   TotalAmount  =_totalAmmount}, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RecuperarTarifa(Managment tarifa)
        {
            int? _Tarifa = 0;
          

                    var retu = _tarifaManagmentRepository.Get().Where(x => x.IdInversor == tarifa.IdInversor && x.IdPortfolio == tarifa.IdPortfolio && x.IdCategory == tarifa.IdCategory).SingleOrDefault();
                    if (retu != null)
                    {
                        _Tarifa = retu.IdTarifa;
                    }
                
             
            
            return Json(new { IdTarifa = _Tarifa }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public ActionResult Add()
        {
            LoadMenu();

            var managment = new Managment();
            if(managment.Base != 0)
            {
                ViewBag.Disabled = true;
            }
            else
            {
                ViewBag.Disabled = false;
            }
            LoadViewBag(managment);




            return View();
        }
        [HttpPost]
        public ActionResult Add(Managment managment)
        {
          
            try
            {
                ViewBag.Success = false;
                LoadMenu();
                LoadViewBag(managment);
                if (ModelState.IsValid)
                {
                    
                    var isExist = Exist(managment.IdInversor, managment.IdPortfolio ?? 0, managment.IdCategory, managment.IdTarifa);
                    if (isExist)
                    {
                        ViewBag.Message = "Existe Este registro";
                    }
                    else
                    {
                        _manageRepository.Insert(managment);
                        ViewBag.Message = "Managment Guardado Correctamente";
                        ViewBag.Success = true;
                        ModelState.Clear();
                    }
                } 

            }catch(ValidationException excepcion)
            {
                excepcion.AddModelError(this.ModelState);
            }
           
            return View(managment);
        }
        [HttpGet]
        public ActionResult Edit(int id = 0)
        {
            LoadMenu();
           
            var management = _manageRepository.GetByID(id);
         //   management.IsSelectedEuro = (management.Fee != null && management.Fee != 0);
            LoadViewBag(management);
            return View(management);
        }
        [HttpPost]
        public ActionResult Edit(Managment managment)
        {
            
            try
            {
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    if (managment.FeeTypeSelected == "Euro")
                    {
                        managment.FeePorcentaje = null;
                        managment.IsSelectedEuro = true;
                        managment.TotalAmount = managment.Base * managment.Fee ?? 1;

                    }
                    else
                    {
                        managment.Fee = null;
                        managment.IsSelectedEuro = false;
                        managment.TotalAmount = (managment.Base * managment.FeePorcentaje ?? 1) / 100;
                    }

                    _manageRepository.Update(managment);
                    ViewBag.Message = "Managment ha Actualizado  Correctamente";
                    ViewBag.Success = true;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
            return View(managment);
        }

        //API
       public ActionResult DetailsManagment(int id =0)
        {
            LoadMenu();
            var management = _manageRepository.GetByID(id);
          
            LoadViewBag(management);
            return View(management);
        }
        public ActionResult Deletes(int id = 0)
        {
            var management = _manageRepository.GetByID(id);
            if(id != 0)
            {
                _manageRepository.Delete(management);
            }
           
           // FacturacionEntities db = new FacturacionEntities();
           // var delete = db.Managment.Where(m => m.IdManagment == id).FirstOrDefault();

          //  db.Managment.Remove(delete);
         //   db.SaveChanges();
            bool success = true;
            //_manageRepository.Delete(management);
            //return Json(new { Base = _base, Fee = _fee, FeePorcentaje = _feePorcentaje, Reference = _reference }, JsonRequestBehavior.AllowGet);

            return Json(new { success = success }, JsonRequestBehavior.AllowGet);
            //return RedirectToAction("Indexs", "Managment"); ;


        }
        private bool Exist(int IdInversor, int Idportfolio, int Idcategory, int IdTarifa)
        {
            var retu = _manageRepository.Get().Where(x => x.IdInversor == IdInversor && x.IdPortfolio == Idportfolio && x.IdCategory == Idcategory && x.IdTarifa == IdTarifa).Count() > 0;
            return retu;
        }
        private void LoadViewBag(Managment managment)
        {
            if (managment == null) { managment = new Managment(); }

            var inversorSelected = managment.IdInversor;
            var tarifaSelected = managment.IdTarifa;
            var categorySelected = managment.IdCategory;
            var portfolioSelected = managment.IdPortfolio;

            var Owner = _ownersrepository.Get().Select(p => p.idCompany).Distinct().ToList();
            var companies = _repositoryCompanies.Get().Where(x => Owner.Contains(x.idCompany));

            var Team = _repositoryTeams.Get().Where(x => x.idPortfolio == portfolioSelected).Select(s => s.idUser).ToList();

            var Owner1 = _ownersrepository.Get().Where(x => x.idCompany == inversorSelected).Select(s => s.idPortfolio).ToList();


            List<Expression<Func<CM_CoM_Companies, bool>>> whereClauseOwners = new List<Expression<Func<CM_CoM_Companies, bool>>> { o => companies.Select(c => c.idCompany).Contains(o.idCompany) };
            ViewBag.ListInversores = new SelectListHelperForRepositoryKepler<CM_CoM_Companies>("idCompany", "businessName").GenericSelectList(_repositoryCompanies, whereClauseOwners, managment.IdInversor);

            List<Expression<Func<PM_Portfolios, bool>>> whereClausePortfolio = new List<Expression<Func<PM_Portfolios, bool>>> { o => Owner1.Contains(o.idPortfolio) };
            ViewBag.ListPortfolios = new SelectListHelperForRepositoryKepler<PM_Portfolios>("IdPortfolio", "name", "name", "idCompany").GenericSelectList(_portfoliosrepository, whereClausePortfolio, managment.IdPortfolio);

            List<Expression<Func<UM_Users, bool>>> whereUsers = new List<Expression<Func<UM_Users, bool>>> { o => Team.Contains(o.idUser) && o.idRol == 9 };
            ViewBag.ListProjectManagment = new SelectListHelperForRepositoryKepler<UM_Users>("idUser", "name", "name", "IdPortfolio").GenericSelectList(_repositoryUsers, whereUsers, managment.IdProjectManager);

            List<Expression<Func<Tarifa, bool>>> whereTarifa = new List<Expression<Func<Tarifa, bool>>> { o => o.IdCategory == categorySelected };
            ViewBag.ListTarifa = new SelectListHelperForRepository<Tarifa>("IdTarifa", "TarifaName", "TarifaName", "IdCategory").GenericSelectList(_tarifasrepository, whereTarifa, managment.IdTarifa);

            ViewBag.ListCategory = new SelectListHelperForRepository<Categorys>("IdCategory", "Category", "Category").GenericSelectList(_categorysrepository, categorySelected);
            ViewBag.PerioDicity = new SelectList(_periodicitysrepository.Get().ToList(), "IdPeriodicity", "Periodicity");






















      

        }

    }
}