using BaseDatos;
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
    public class ProjectMangerController : BaseController
    {
        private FacturacionEntities context;
        private GenericRepository<ProjectManagers> _projectManagerRepository;


        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        private GenericRepositoryKepler<UM_Users> _repositoryUsers;
        private GenericRepositoryKepler<PM_Teams> _repositoryTeams;
        public ProjectMangerController()
        {
            context = new FacturacionEntities();
            _projectManagerRepository = new GenericRepository<ProjectManagers>(context);

            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
            _repositoryUsers = new GenericRepositoryKepler<UM_Users>(new keplerEntities());
            _repositoryTeams = new GenericRepositoryKepler<PM_Teams>(new keplerEntities());
        }
        // GET: ProjectManger
        public ActionResult Index()
        {
            LoadMenu();

            return View();
        }
        [HttpGet]
        public ActionResult AddEditProjectManger(int id = 0)
        {
            //try
            //{
            //    ProjectManagers project = ProjectManagers.GetProjectManager(id);
            //    return View(project);
            //}
            //catch (Exception ex)
            //{

            //    throw ex;
            //}
            return View();
           
        }
        public ActionResult AddEditProjectManger(ProjectManagers projectManager)
        {
            //LoadMenu();
            //try
            //{
            //    if (ModelState.IsValid)
            //    {
            //        projectManager.GuardarEditar();
            //        ModelState.Clear();
            //    }

            //    return View();
            //}
            //catch (Exception ex)
            //{

            //    throw ex;
            //}
            return View();

        }
        public JsonResult ProjectManagmentBYPortfolio(int? id)
        {
            if (id == null || (id <= 0))
            {
                return this.Json(null, JsonRequestBehavior.AllowGet);
            }
            
            var Team = _repositoryTeams.Get().Where(x => x.idPortfolio == id).Select(s => s.idUser).ToList();
         

            var data = _repositoryUsers.Get(new List<Expression<Func<UM_Users, bool>>> { o => Team.Contains(o.idUser) && o.idRol == 9 }).OrderBy(o => o.name);

            var dataJson = (from p in data
                            select new
                            {
                                key = p.idUser,
                                value = p.name + " " + p.lastname1 + " " + p.lastname2
                            });

            return this.Json(dataJson, JsonRequestBehavior.AllowGet);
        }
    }
}