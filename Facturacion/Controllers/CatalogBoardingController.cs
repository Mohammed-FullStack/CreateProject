using BaseDatos;
using BaseDatos.BusinessLogic;
using BaseDatos.Model;
using BaseDatos.Model.Repocitory;
using BaseDatos.Repository;
using Negocio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace Facturacion.Controllers
{
    public class CatalogBoardingController : BaseController
    {
        private CatalogBoardingRepository _catalogBoardingRepository;

        private GenericRepository<Inversores> _inversorRepository;
        private GenericRepository<ProjectManagers> _projectManagersrepository;
        private GenericRepository<Periodicitys> _periodicitysrepository;
        private GenericRepository<PortFolios> _portFoliosrepository;
        private GenericRepository<Categorys> _categorysrepository;


        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        private GenericRepositoryKepler<UM_Users> _repositoryUsers;
        private GenericRepositoryKepler<PM_Teams> _repositoryTeams;

        public CatalogBoardingController()
        {
            _catalogBoardingRepository = new CatalogBoardingRepository(new FacturacionEntities());

            _inversorRepository = new GenericRepository<Inversores>(new FacturacionEntities());
            _projectManagersrepository = new GenericRepository<ProjectManagers>(new FacturacionEntities());
            _periodicitysrepository = new GenericRepository<Periodicitys>(new FacturacionEntities());
            _portFoliosrepository = new GenericRepository<PortFolios>(new FacturacionEntities());
            _categorysrepository = new GenericRepository<Categorys>(new FacturacionEntities());

            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
            _repositoryUsers = new GenericRepositoryKepler<UM_Users>(new keplerEntities());
            _repositoryTeams = new GenericRepositoryKepler<PM_Teams>(new keplerEntities());
        }
        // GET: CatalogBoarding
        public ActionResult ListCatalogBoarding()
        {
            base.LoadCurrentUser();
            try
            {
                
                LoadMenu();
                var Catalog_Boarding = new Catalog_Boarding();
                LoadViewBag(Catalog_Boarding);

                var Catalogboardings = _catalogBoardingRepository.Get().ToList();

                foreach (var boar in Catalogboardings)
                {
                    boar.InversorName = _repositoryCompanies.Get().Where(c => c.idCompany == boar.IdInversor).SingleOrDefault().businessName;
                    boar.PortfolioName = _portfoliosrepository.Get().Where(p => p.idPortfolio == boar.IdPortfolio).SingleOrDefault().name;
                    boar.ProjectManagerName = _repositoryUsers.Get().Where(m => m.idUser == boar.IdProjectManager).Select(u => (u.name + " " + u.lastname1 + " " + u.lastname2)).SingleOrDefault();
                }


               // var Lists = _catalogBoardingRepository.Get().ToList();
                return View(Catalogboardings);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        //public ActionResult RunSherch(int? inversor, int? portfolio, int? projectmanager, int? category, int? periodicity)
        //{
        //    LoadMenu();
        //    base.LoadCurrentUser();
        //    try
        //    {
        //        List<CatalogBoardingModel> boardings = new List<CatalogBoardingModel>();
        //        if (inversor != null || portfolio !=null || projectmanager != null || category != null || periodicity != null)
        //        {
        //            boardings = CatalogBoardingModel.AdvancedSearch(Convert.ToInt32(inversor), Convert.ToInt32(portfolio), Convert.ToInt32(projectmanager), Convert.ToInt32(category), Convert.ToInt32(periodicity));
        //        }
        //        return  PartialView("DataGrid",boardings);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}


        [HttpGet]
        public ActionResult AddCatalogBoarding()
        {
            LoadMenu();
            base.LoadCurrentUser();
            try
            {

                var Catalog_Boarding = new Catalog_Boarding();
                LoadViewBag(Catalog_Boarding);
                return View();
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
        }
        [HttpPost]
        public ActionResult AddCatalogBoarding(Catalog_Boarding catalog)
        {
            LoadMenu();
            base.LoadCurrentUser();
            LoadViewBag(catalog);
            try
            {
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    var isExist = Exist(catalog.IdPortfolio , catalog.IdInversor, catalog.IdProjectManager, catalog.idCategory, catalog.IdPeriodicity);
                    if (isExist)
                    {
                        ViewBag.Message = "Existe Este registro";
                    }
                    else
                    {
                        _catalogBoardingRepository.Insert(catalog);
                        ModelState.Clear();
                        ViewBag.Message = "Catalog_Boarding Ha Guardado Correctamente";
                        ViewBag.Success = true;
                      
                    }
                }
                
                
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return View(catalog);
        }
        [HttpGet]
        public ActionResult EditCatalogBoarding(int id = 0)
        {
            LoadMenu();
            base.LoadCurrentUser();
            try
            {
           
                var GetId = _catalogBoardingRepository.GetByID(id);
                LoadViewBag(GetId);
                return View(GetId);
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        [HttpPost]
        public ActionResult EditCatalogBoarding(Catalog_Boarding catalog)
        {
            LoadMenu();
            base.LoadCurrentUser();
            try
            {
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    LoadViewBag(catalog);
                    _catalogBoardingRepository.Update(catalog);
                    ViewBag.Message = "Catalog_Boarding Ha Actualizado Correctamente";
                    ViewBag.Success = true;
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }

            return View();
        }
        public ActionResult Deletes(int id = 0)
        {
            var CatalogBoarding = _catalogBoardingRepository.GetByID(id);
            _catalogBoardingRepository.Delete(CatalogBoarding);
            bool success = true;


            return Json(new { success = success }, JsonRequestBehavior.AllowGet);


        }
        private bool Exist(int Idportfolio, int IdInversor, int IdprojectManager, int Idcategory, int Idperiodisity)
        {
            var retu = _catalogBoardingRepository.Get().Where(x => x.IdPortfolio == Idportfolio && x.IdInversor == IdInversor && x.IdProjectManager == IdprojectManager && x.idCategory == Idcategory && x.IdPeriodicity == Idperiodisity).Count() > 0;
            return retu;
        }

        private void LoadViewBag(Catalog_Boarding catalog_Boarding)
        {
        

            catalog_Boarding = catalog_Boarding ?? new Catalog_Boarding();
            
                 
            
            var inversorSelected = catalog_Boarding.IdInversor;
            var portfolioSelected = catalog_Boarding.IdPortfolio;





            var Owner = _ownersrepository.Get().Select(p => p.idCompany).Distinct().ToList();
            var companies = _repositoryCompanies.Get().Where(x => Owner.Contains(x.idCompany));

            var Team = _repositoryTeams.Get().Where(x => x.idPortfolio == portfolioSelected).Select(s => s.idUser).ToList();

            var Owner1 = _ownersrepository.Get().Where(x => x.idCompany == inversorSelected).Select(s => s.idPortfolio).ToList();


            List<Expression<Func<CM_CoM_Companies, bool>>> whereClauseOwners = new List<Expression<Func<CM_CoM_Companies, bool>>> { o => companies.Select(c => c.idCompany).Contains(o.idCompany) };
            ViewBag.ListInversores = new SelectListHelperForRepositoryKepler<CM_CoM_Companies>("idCompany", "businessName").GenericSelectList(_repositoryCompanies, whereClauseOwners, catalog_Boarding.IdInversor);

            List<Expression<Func<PM_Portfolios, bool>>> whereClausePortfolio = new List<Expression<Func<PM_Portfolios, bool>>> { o => Owner1.Contains(o.idPortfolio) };
            ViewBag.ListPortfolios = new SelectListHelperForRepositoryKepler<PM_Portfolios>("IdPortfolio", "name", "name", "idCompany").GenericSelectList(_portfoliosrepository, whereClausePortfolio, catalog_Boarding.IdPortfolio);

            List<Expression<Func<UM_Users, bool>>> whereUsers = new List<Expression<Func<UM_Users, bool>>> { o => Team.Contains(o.idUser) && o.idRol == 9 };
            ViewBag.ListProjectManagment = new SelectListHelperForRepositoryKepler<UM_Users>("idUser", "name", "name", "IdPortfolio").GenericSelectList(_repositoryUsers, whereUsers, catalog_Boarding.IdProjectManager);

            ViewBag.Category = new SelectList(_categorysrepository.Get().ToList(), "IdCategory", "Category");
            ViewBag.PerioDicity = new SelectList(_periodicitysrepository.Get().ToList(), "IdPeriodicity", "Periodicity");

        }

    }
}