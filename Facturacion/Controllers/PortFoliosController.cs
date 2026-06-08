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
    public class PortFoliosController : BaseController
    {
        private FacturacionEntities context;
        private GenericRepository<PortFolios> _portfoliosRepository;

        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        public PortFoliosController()
        {
            context = new FacturacionEntities();
            _portfoliosRepository = new GenericRepository<PortFolios>(context);

            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
        }
        // GET: PortFolios
        public ActionResult Index()
        {
            LoadMenu();
            return View();
        }
        [HttpGet]
        public ActionResult AddEditPortFolios(int id = 0)
        {
            LoadMenu();
            base.LoadCurrentUser();
            try
            {
               // PortfoliosModel portfolio = PortfoliosModel.GetPortfolio(id);
                return View(new PortFolios());
            }
            catch (Exception ex)
            {
                throw ex;
            }
          
        }
        [HttpPost]
        public ActionResult AddEditPortFolios(PortFolios portfolio)
        {
            LoadMenu();
            base.LoadCurrentUser();
            try
            {
                if (ModelState.IsValid)
                {
                 //   portfolio.GuardarEditar();
                    ModelState.Clear();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View();
        }
        public JsonResult PortfolioByInversor(int? id)
        {
            if (id == null || (id <= 0))
            {
                return this.Json(null, JsonRequestBehavior.AllowGet);
            }
            
            var Owner = _ownersrepository.Get().Where(x => x.idCompany == id).Select(s => s.idPortfolio).ToList();
            
            var data = _portfoliosrepository.Get(new List<Expression<Func<PM_Portfolios, bool>>> { o => Owner.Contains(o.idPortfolio)}).OrderBy(o => o.name);

            var dataJson = (from p in data
                            select new
                            {
                                key = p.idPortfolio,
                                value = p.name 
                            });

            return this.Json(dataJson, JsonRequestBehavior.AllowGet);
        }
    }
}