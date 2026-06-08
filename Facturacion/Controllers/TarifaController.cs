using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using BaseDatos;
using BaseDatos.Repository;
using Negocio.Models;
namespace Facturacion.Controllers
{
    public class TarifaController : BaseController
    {
        private FacturacionEntities context;
        private GenericRepository<Tarifa> _tarifarepository;
        private GenericRepository<Tarifa_Liquidation_Secured> _tarifasecuredrepository;
        private GenericRepository<Tarifa_Liquidation_Reo> _tarifareorepository;
        private GenericRepository<Tarifa_Liquidation_Unsecured> _tarifaunsecuredrepository;
        private GenericRepository<TarifaManagment> _tarifamangmentrepository;
        private GenericRepository<Sub_Categogy> _subCategoryrepository;
        
        public TarifaController()
        {
            context = new FacturacionEntities();
            _tarifarepository = new GenericRepository<Tarifa>(context);
            _tarifasecuredrepository = new GenericRepository<Tarifa_Liquidation_Secured>(context);
            _tarifareorepository = new GenericRepository<Tarifa_Liquidation_Reo>(context);
            _tarifaunsecuredrepository = new GenericRepository<Tarifa_Liquidation_Unsecured>(context);
            _tarifamangmentrepository = new GenericRepository<TarifaManagment>(context);
            _subCategoryrepository = new GenericRepository<Sub_Categogy>(context);
        }

        // GET: Tarifa
        public ActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public ActionResult AddEditTarifa(int id = 0)
        {
            base.LoadCurrentUser();
            try
            {
              var tarifa =  _tarifarepository.GetByID(id);
                return View(tarifa);
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        [HttpPost]
        public ActionResult AddEditTarifa(Tarifa _Tarifa)
        {
            base.LoadCurrentUser();
            try
            {
                if (ModelState.IsValid)
                {
                    _tarifarepository.Update(_Tarifa);
                    ModelState.Clear();

                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return View();
        }
        public JsonResult TarifaByCategory(int? id, bool isManagment = false)
        {
            if (id == null || (id <= 0))
            {
                return this.Json(null, JsonRequestBehavior.AllowGet);
            }

            IQueryable dataJson;
            if (isManagment)
            {
                var dataTarifaManagement = _tarifamangmentrepository.Get();
                switch (id)
                {
                    case 1:
                        
                        dataTarifaManagement = dataTarifaManagement.Where(p => p.IdCategory == id);
                        break;
                    case 2:
                        
                        dataTarifaManagement = dataTarifaManagement.Where(p => p.IdCategory == id);
                        break;
                    case 3:
                     
                        dataTarifaManagement = dataTarifaManagement.Where(p => p.IdCategory == id);
                        break;
                }

                //var data = _tarifarepository.Get(new List<Expression<Func<Tarifa, bool>>> { o => o.IdCategory == id }).OrderBy(o => o.TarifaName);
                dataTarifaManagement = dataTarifaManagement.OrderBy(p => p.Tarifa.TarifaName);
                dataJson = (from p in dataTarifaManagement
                            select new
                            {
                                key = p.IdTarifa,
                                value = p.Tarifa.TarifaName
                            });
            }
            else
            {
               // var tarfiaBysubCategory  = 
               
                var dataTarifa = _tarifarepository.Get();

                switch (id)
                {
                    case 1:
                        var dataSecured = _tarifasecuredrepository.Get().Select(p => p.IdTarifa).ToList();
                        dataTarifa = dataTarifa.Where(p => dataSecured.Contains(p.IdTarifa));
                        break;
                    case 2:
                        var dataREO = _tarifareorepository.Get().Select(p => p.IdTarifa).ToList();
                        dataTarifa = dataTarifa.Where(p => dataREO.Contains(p.IdTarifa));
                        break;
                    case 3:
                        var dataUnsecured = _tarifaunsecuredrepository.Get().Select(p => p.IdTarifa).ToList();
                        dataTarifa = dataTarifa.Where(p => dataUnsecured.Contains(p.IdTarifa));
                        break;
                }

                //var data = _tarifarepository.Get(new List<Expression<Func<Tarifa, bool>>> { o => o.IdCategory == id }).OrderBy(o => o.TarifaName);
                dataTarifa = dataTarifa.OrderBy(p => p.TarifaName);
                dataJson = (from p in dataTarifa
                            select new
                            {
                                key = p.IdTarifa,
                                value = p.TarifaName
                            });
            }
           
            
            

            return this.Json(dataJson, JsonRequestBehavior.AllowGet);
        }
        public JsonResult TarifaBySubCategory(int? id, bool isLiqudation = false)
        {
            if (id == null || (id <= 0))
            {
                return this.Json(null, JsonRequestBehavior.AllowGet);
            }

            IQueryable dataJson;
            if (isLiqudation)
            {
             

                var dataTarifasubCategory = _tarifarepository.Get();
                switch (id)
                {
                    case 1:

                        dataTarifasubCategory = dataTarifasubCategory.Where(p => p.IdSubCategory == id);
                        break;
                    case 2:

                        dataTarifasubCategory = dataTarifasubCategory.Where(p => p.IdSubCategory == id);
                        break;
                    case 3:

                        dataTarifasubCategory = dataTarifasubCategory.Where(p => p.IdSubCategory == id);
                        break;
                }

                //var data = _tarifarepository.Get(new List<Expression<Func<Tarifa, bool>>> { o => o.IdCategory == id }).OrderBy(o => o.TarifaName);
                dataTarifasubCategory = dataTarifasubCategory.OrderBy(p => p.TarifaName);
                dataJson = (from p in dataTarifasubCategory
                            select new
                            {
                                key = p.IdTarifa,
                                value = p.TarifaName
                            });
            }
            else
            {
                // var tarfiaBysubCategory  = 

                var dataTarifa = _tarifarepository.Get();

                switch (id)
                {
                    case 1:
                        var dataSecured = _tarifasecuredrepository.Get().Select(p => p.IdTarifa).ToList();
                        dataTarifa = dataTarifa.Where(p => dataSecured.Contains(p.IdTarifa));
                        break;
                    case 2:
                        var dataREO = _tarifareorepository.Get().Select(p => p.IdTarifa).ToList();
                        dataTarifa = dataTarifa.Where(p => dataREO.Contains(p.IdTarifa));
                        break;
                    case 3:
                        var dataUnsecured = _tarifaunsecuredrepository.Get().Select(p => p.IdTarifa).ToList();
                        dataTarifa = dataTarifa.Where(p => dataUnsecured.Contains(p.IdTarifa));
                        break;
                }

                //var data = _tarifarepository.Get(new List<Expression<Func<Tarifa, bool>>> { o => o.IdCategory == id }).OrderBy(o => o.TarifaName);
                dataTarifa = dataTarifa.OrderBy(p => p.TarifaName);
                dataJson = (from p in dataTarifa
                            select new
                            {
                                key = p.IdTarifa,
                                value = p.TarifaName
                            });
            }




            return this.Json(dataJson, JsonRequestBehavior.AllowGet);
        }
    }
}