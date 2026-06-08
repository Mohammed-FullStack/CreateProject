using BaseDatos;
using BaseDatos.Model;
using BaseDatos.Model.Repocitory;
using BaseDatos.Repository;
using Facturacion.Models.ViewModels;
using Negocio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace Facturacion.Controllers
{
    public class BoardingController : BaseController
    {
        private BoardingRepository _boardingRepository;

        private GenericRepository<Inversores> _inversorRepository;
        private GenericRepository<ProjectManagers> _projectManagersrepository;
        private GenericRepository<Periodicitys> _periodicitysrepository;
        private GenericRepository<PortFolios> _portFoliosrepository;
        private GenericRepository<Categorys> _categorysrepository;
        private GenericRepository<Catalog_Boarding> _catalogBoardingrepository;

        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        private GenericRepositoryKepler<UM_Users> _repositoryUsers;
        private GenericRepositoryKepler<PM_Teams> _repositoryTeams;

        public BoardingController()
        {
            _boardingRepository = new BoardingRepository(new FacturacionEntities());

            _inversorRepository = new GenericRepository<Inversores>(new FacturacionEntities());
            _projectManagersrepository = new GenericRepository<ProjectManagers>(new FacturacionEntities());
            _periodicitysrepository = new GenericRepository<Periodicitys>(new FacturacionEntities());
            _portFoliosrepository = new GenericRepository<PortFolios>(new FacturacionEntities());
            _categorysrepository = new GenericRepository<Categorys>(new FacturacionEntities());
            _catalogBoardingrepository = new GenericRepository<Catalog_Boarding>(new FacturacionEntities());

            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
            _repositoryUsers = new GenericRepositoryKepler<UM_Users>(new keplerEntities());
            _repositoryTeams = new GenericRepositoryKepler<PM_Teams>(new keplerEntities());
        }
        // GET: boarding
        public ActionResult Index()
        {
            LoadMenu();
            var boarding = new Boarding();
            DataViewBag(boarding);
            return View();
        }

        public ActionResult ListaBoarding()
        {
            DataViewBag(null);
            LoadMenu();

            var boardings = _boardingRepository.Get().ToList();

            foreach (var boar in boardings)
            {
                boar.InversorName = _repositoryCompanies.Get().Where(c => c.idCompany == boar.IdInversor).SingleOrDefault().businessName;
                boar.PortfolioName = _portfoliosrepository.Get().Where(p => p.idPortfolio == boar.IdPortfolio).SingleOrDefault().name;
                boar.ProjectManagerName = _repositoryUsers.Get().Where(m => m.idUser == boar.IdProjectManager).Select(u => (u.name + " " + u.lastname1 + " " + u.lastname2)).SingleOrDefault();
            }

            //var lista = _boardingRepository.Get().ToList();
            return View(boardings);
        }


        [HttpGet]
        public ActionResult Guardarboarding()
        {


            LoadMenu();
            var boarding = new Boarding();
            DataViewBag(boarding);
            return View();
        }
        [HttpPost]
        public ActionResult Guardarboarding(Boarding brding)
        {

            LoadMenu();

            DataViewBag(brding);
            try
            {
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    var isExist = Exist(brding.IdPortfolio, brding.IdInversor, brding.IdProjectManager, brding.idCategory);
                    if (isExist)
                    {
                        ViewBag.Message = "Existe Este registro";
                    }
                    else
                    {

                        _boardingRepository.Insert(brding);
                        ModelState.Clear();
                        ViewBag.Message = "Boarding Guardado Correctamente";
                        ViewBag.Success = true;

                    }


                }

                return View(brding);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        [HttpGet]
        public ActionResult Editarboarding(int id = 0)
        {
            LoadMenu();


            var boarding = _boardingRepository.GetByID(id);
            DataViewBag(boarding);
            return View(boarding);
        }
        [HttpPost]
        public ActionResult Editarboarding(Boarding boarding)
        {

            LoadMenu();
            var liquidation = new Liquidation();
            DataViewBag(boarding);
            ViewBag.Success = false;
            if (ModelState.IsValid)
            {


                _boardingRepository.Update(boarding);
                ViewBag.Message = "Boarding Ha Actualizado Correctamente";
                ViewBag.Success = true;

            }
            return View(boarding);


        }

        public ActionResult DetailsBoarding(int id = 0)
        {
            LoadMenu();
            var boarding = _boardingRepository.GetByID(id);
            DataViewBag(boarding);
            return View(boarding);
        }

        [HttpPost]
        public ActionResult Deletes(int id = 0)
        {
            var boarding = _boardingRepository.GetByID(id);
            bool success = false;

            if (boarding != null)
            {
                _boardingRepository.Delete(boarding);
                success = true;
            }



            return Json(new { success = success }, JsonRequestBehavior.AllowGet);


        }
        private bool Exist(int Idportfolio, int IdInversor, int IdprojectManager, int Idcategory)
        {
            var retu = _boardingRepository.Get().Where(x => x.IdPortfolio == Idportfolio && x.IdInversor == IdInversor && x.IdProjectManager == IdprojectManager && x.idCategory == Idcategory).Count() > 0;
            return retu;
        }
        //public JsonResult GetStatelist(int idinversor)
        //{
        //    FacturacionEntities db = new FacturacionEntities();
        //    db.Configuration.ProxyCreationEnabled = false;
        //    List<PortFolios> portFolios = db.PortFolios.Where(p => p.IdInversor == idinversor).ToList();
        //    return Json(portFolios, JsonRequestBehavior.AllowGet);
        //}

        private void NombreWidhtViewbage()
        {

        }

        //public JsonResult GetBoaeding(Boarding boarding)
        //{
        //    var CatalogBoarding = _catalogBoardingrepository.Get().Where(x => x.IdInversor == boarding.IdInversor && x.IdPortfolio == boarding.IdPortfolio && x.IdProjectManager == boarding.IdProjectManager && x.idCategory == boarding.idCategory && x.IdPeriodicity == boarding.IdPeriodicity);
        //    return Json();
        //}

        private void DataViewBag(Boarding boarding)
        {

            boarding = boarding ?? new Boarding();

            var inversorSelected = boarding.IdInversor;
            var portfolioSelected = boarding.IdPortfolio ;

            var Owner = _ownersrepository.Get().Select(p => p.idCompany).Distinct().ToList();
            var companies = _repositoryCompanies.Get().Where(x => Owner.Contains(x.idCompany));
            
            var Team = _repositoryTeams.Get().Where(x => x.idPortfolio == portfolioSelected).Select(s => s.idUser).ToList();

            var Owner1 = _ownersrepository.Get().Where(x => x.idCompany == inversorSelected).Select(s => s.idPortfolio).ToList();

       
            List< Expression < Func<CM_CoM_Companies, bool> >> whereClauseOwners = new List<Expression<Func<CM_CoM_Companies, bool>>> { o => companies.Select(c => c.idCompany).Contains(o.idCompany) };
            ViewBag.ListInversores = new SelectListHelperForRepositoryKepler<CM_CoM_Companies>("idCompany", "businessName").GenericSelectList(_repositoryCompanies, whereClauseOwners, boarding.IdInversor);

            List<Expression<Func<PM_Portfolios, bool>>> whereClausePortfolio = new List<Expression<Func<PM_Portfolios, bool>>> { o => Owner1.Contains(o.idPortfolio) };
            ViewBag.ListPortfolios = new SelectListHelperForRepositoryKepler<PM_Portfolios>("IdPortfolio", "name", "name", "idCompany").GenericSelectList(_portfoliosrepository, whereClausePortfolio, boarding.IdPortfolio);
        
            List<Expression<Func<UM_Users, bool>>> whereUsers = new List<Expression<Func<UM_Users, bool>>> { o => Team.Contains(o.idUser) && o.idRol == 9 };
            ViewBag.ListProjectManagment = new SelectListHelperForRepositoryKepler<UM_Users>("idUser", "name", "name", "IdPortfolio").GenericSelectList(_repositoryUsers, whereUsers, boarding.IdProjectManager);
            
           ViewBag.Category = new SelectList(_categorysrepository.Get().ToList(), "IdCategory", "Category");
           ViewBag.PerioDicity = new SelectList(_periodicitysrepository.Get().ToList().Where(x => x.IdPeriodicity == 1), "IdPeriodicity", "Periodicity");

        }

    }
}