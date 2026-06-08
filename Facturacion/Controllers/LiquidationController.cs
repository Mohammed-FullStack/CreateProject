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
    public class LiquidationController : BaseController
    {
    
        private FacturacionEntities context;
        private LiquidationRepository _liquidationRepository;
        private TarifaSecuredRepository _tarifaSecuredRepository;
        private GenericRepository<Inversores> _inversorRepository;
        private GenericRepository<Sub_Categogy> _subCatalogrepository;

        private GenericRepository<PortFolios> _portFoliosrepository;
        private GenericRepository<ProjectManagers> _projectManagersrepository;
        private GenericRepository<Categorys> _categorysrepository;
        private GenericRepository<Periodicitys> _periodicitysrepository;
        private GenericRepository<Tarifa> _tarifarepository;
        private TarifaUnsecuredRepository _tarifaUnsecuredRepository;
        private TarifaReoRepository _tarifaReoRepository;

        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        private GenericRepositoryKepler<UM_Users> _repositoryUsers;
        private GenericRepositoryKepler<PM_Teams> _repositoryTeams;

        public LiquidationController()
        {
            context = new FacturacionEntities();
            _liquidationRepository = new LiquidationRepository(context);
            _inversorRepository = new GenericRepository<Inversores>(context);
            _subCatalogrepository = new GenericRepository<Sub_Categogy>(context);
            _portFoliosrepository = new GenericRepository<PortFolios>(context);
            _projectManagersrepository = new GenericRepository<ProjectManagers>(context);
            _categorysrepository = new GenericRepository<Categorys>(context);
            _periodicitysrepository = new GenericRepository<Periodicitys>(context);
            _tarifarepository = new GenericRepository<Tarifa>(context);
            _tarifaSecuredRepository = new TarifaSecuredRepository(context);
            _tarifaUnsecuredRepository = new TarifaUnsecuredRepository(context);
            _tarifaReoRepository = new TarifaReoRepository(context);

            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
            _repositoryUsers = new GenericRepositoryKepler<UM_Users>(new keplerEntities());
            _repositoryTeams = new GenericRepositoryKepler<PM_Teams>(new keplerEntities());
        }

        public ActionResult ListLiquidation()
        {
          
            try
            {
                LoadMenu();
                var liquidation = new Liquidation();
                DataVewBag(liquidation);

                var liquid = _liquidationRepository.Get().ToList();

                foreach (var likd in liquid)
                {
                    likd.InversorName = _repositoryCompanies.Get().Where(c => c.idCompany == likd.IdInversor).SingleOrDefault().businessName;
                    likd.PortfolioName = _portfoliosrepository.Get().Where(p => p.idPortfolio == likd.IdPortfolio).SingleOrDefault().name;
                    likd.ProjectManagerName = _repositoryUsers.Get().Where(m => m.idUser == likd.IdProjectManager).Select(u => (u.name + " " + u.lastname1 + " " + u.lastname2)).SingleOrDefault();
                }
               // var lista = _liquidationRepository.Get().ToList();
                return View(liquid);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        [HttpGet]
        public ActionResult AddLiquidation()
        {
            var liquidation = new Liquidation();
           
            DataVewBag(liquidation);
            //ViewBag.SubCategory = _liquidationRepository.Get().Select(x => x.IdSubCategory).FirstOrDefault();
            
            LoadMenu();
            return View();
        }
        [HttpPost]
        public ActionResult AddLiquidation(Liquidation liquidation)
        {
           
            DataVewBag(liquidation);
            LoadMenu();
            try
            {
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    var isExist = Exist(liquidation.IdPortfolio , liquidation.IdInversor, liquidation.IdProjectManager, liquidation.idCategory);
                    if (isExist)
                    {
                        ViewBag.Message = "Existe Este registro";
                    }
                    else
                    {
                        if (liquidation.TotalAmount != 0)
                        {


                            if (liquidation.idCategory == 1)
                            {

                            }
                            else if (liquidation.idCategory == 2)
                            {
                                liquidation.IdSubCategory = 0;
                            }
                            else if (liquidation.idCategory == 3)
                            {
                                liquidation.IdSubCategory = 0;
                            }
                            _liquidationRepository.Insert(liquidation);
                            ViewBag.Message = "Liquidation Guardado Correctamente";
                            ViewBag.Success = true;
                            ModelState.Clear();
                        }
                        else
                        {
                            ModelState.AddModelError("TotalAmount", "El totalAmount no peude ser 0");
                        }
                    }
                }
               
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View(liquidation);
        }
        //public JsonResult GetLiquidation(int? IdInversor, int? IdPortfolio, int? IdSub_Categogy, string IdTarifa, int? IdCategory, decimal? baseAmmount)
        [HttpPost]
        public JsonResult GetLiquidation(Liquidation liq)
        {

            decimal? _fee = 0;
            decimal? _feeEuro = 0;
            string _reference = "";
            decimal? _totalAmmount = 0;
            
            //var liquidation = _liquidationRepository.GetByID(liq.IdCategory);



            var Category = _categorysrepository.GetByID(liq.idCategory);
                if (Category != null)
                {
                    if (Category.Category == "Secured")
                    {

                        var tarifas = _tarifaSecuredRepository.Get().Where(t => t.IdInversor == liq.IdInversor && t.IdPortfolio == liq.IdPortfolio && t.IdSubCategory == liq.IdSubCategory && t.IdTarifa == liq.IdTarifa).SingleOrDefault();
                    if (tarifas != null)
                    {
                        if (tarifas.FeeEuro != null)
                        {
                            _feeEuro = tarifas.FeeEuro;
                            _reference = tarifas.Reference;
                          //  var total1 = liq.Base * tarifas.FeeEuro;
                            _totalAmmount = _feeEuro;

                           
                        }
                        else
                        {
                            _fee = tarifas.Fee;
                            _reference = tarifas.Reference;
                            var fee = tarifas.Fee;
                            var total = liq.Base * fee  / 100;
                            _totalAmmount = total;
                            
                        }

                    }

                    }
                else if (Category.Category == "REO")
                {
                    var tarifaReo = _tarifaReoRepository.Get().Where(r => r.IdInversor == liq.IdInversor && r.IdPortfolio == liq.IdPortfolio && r.IdTarifa == liq.IdTarifa).SingleOrDefault();

                    if (tarifaReo != null)
                    {
                        if (tarifaReo.FeeEuro != null)
                        {
                           // var total1 = liq.Base * tarifaReo.FeeEuro;
                            _totalAmmount = tarifaReo.FeeEuro;
                            _feeEuro = tarifaReo.FeeEuro;

                            _reference = tarifaReo.Reference;

                        }
                        else
                        {
                            var fee = tarifaReo.Fee;
                            var total = liq.Base * fee / 100;
                            _totalAmmount = total;
                            _fee = tarifaReo.Fee;
                            _reference = tarifaReo.Reference;
                            
                        }
                    }
                }
                else if (Category.Category == "Unsecured")
                {

                    var tarifaUnsegured = _tarifaUnsecuredRepository.Get().Where(u => u.IdInversor == liq.IdInversor && u.IdPortfolio == liq.IdPortfolio && u.IdTarifa == liq.IdTarifa).SingleOrDefault();
                    if (tarifaUnsegured != null)
                    {
                        
                            var resultTotal = calculateBase(tarifaUnsegured, liq.Base);
                            _totalAmmount = resultTotal[0];
                            _fee = resultTotal[1];
                            _reference = tarifaUnsegured.Reference;
                        
                    }
                }

            }

            
            return Json(new { Fee = _fee, Reference = _reference, TotalAmmount = _totalAmmount , FeeEuro = _feeEuro}, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult RecuperarSubCategory(Liquidation subcatalog)
        {
            int? _SubCategory = 0;
            var Category = _categorysrepository.GetByID(subcatalog.idCategory);
            if (Category != null)
            {
                if (Category.Category == "Secured")
                {

                    var retu = _tarifaSecuredRepository.Get().Where(x => x.IdInversor == subcatalog.IdInversor && x.IdPortfolio == subcatalog.IdPortfolio).SingleOrDefault();
                    if (retu != null)
                    {
                        _SubCategory = retu.IdSubCategory;
                    }
                }
                else if (Category.Category == "Unsecured")
                {
                    _SubCategory = 0;
                }


                else if (Category.Category == "REO")
                {
                    _SubCategory = 0;
                }
            }
            return Json(new { IdSubCategory = _SubCategory }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult RecuperarTarifa(Liquidation tarifa)
        {
            int? _Tarifa = 0;
            var Category = _categorysrepository.GetByID(tarifa.idCategory);
            if (Category != null)
            {
                if (Category.Category == "Secured")
                {

                    var retu = _tarifaSecuredRepository.Get().Where(x => x.IdInversor == tarifa.IdInversor && x.IdPortfolio == tarifa.IdPortfolio && x.IdTarifaLiquidationSecured == tarifa.idCategory && x.IdSubCategory == tarifa.IdSubCategory).SingleOrDefault();
                    if (retu != null)
                    {
                        _Tarifa = retu.IdTarifa;
                    }
                }
                else if (Category.Category == "Unsecured")
                {
                    _Tarifa = 0;
                }


                else if (Category.Category == "REO")
                {
                    _Tarifa = 0;
                }
            }
            return Json(new { IdTarifa = _Tarifa }, JsonRequestBehavior.AllowGet);
        }


        public decimal[] calculateBase(Tarifa_Liquidation_Unsecured tarifa, decimal? baseAmmount)
        {
           // decimal result = 0;

            //Algortimo TRAMOS

            var tram1 = tarifa.Tramo1;
            var tram2 = tarifa.Tramo2;
            var tram3 = tarifa.Tramo3;


            var tramoFee1 = tarifa.TramoFee1;
            var tramoFee2 = tarifa.TramoFee2;
            var tramoFee3 = tarifa.TramoFee3;
            var tramoFee4 = tarifa.TramoFee4;

            decimal total1 = 0;
            decimal total2 = 0;
            decimal total3 = 0;
            decimal total4 = 0;

            if (baseAmmount > tram1)
            {
                total1 = Convert.ToDecimal(tram1 * tramoFee1 / 100);
                if (baseAmmount > tram2)
                {
                    total2 = Convert.ToDecimal((tram2 - tram1) * tramoFee2 / 100);
                    if (baseAmmount > tram3)
                    {
                        total3 = Convert.ToDecimal((tram3 - tram2) * tramoFee3 / 100);
                        total4 = Convert.ToDecimal((baseAmmount - tram3) * tramoFee4 / 100);
                    }
                    else
                    {
                        total3 = Convert.ToDecimal((baseAmmount - tram2) * tramoFee3 / 100);
                    }
                }
                else
                {
                    total2 = Convert.ToDecimal((baseAmmount - tram1) * tramoFee2 / 100);
                }
            }
            else
            {
                total1 = Convert.ToDecimal(baseAmmount * tramoFee1 / 100);
            }


            var totalfee = total1 + total2 + total3 + total4;

            var totalAmout = baseAmmount * totalfee / 100;


            var calcular = totalfee / baseAmmount;
            decimal[] resultArray = new decimal[2];
            resultArray[0] = Convert.ToDecimal(totalfee);

            resultArray[1] = Convert.ToDecimal(calcular);//calculate el Fee
            return resultArray;


        }
        [HttpGet]
        public ActionResult EditLiquidation(int id = 0)
        {
            try
            {
                LoadMenu();
                
                var GetId = _liquidationRepository.GetByID(id);
                if (GetId.idCategory == 3)
                {
                    GetId.IdSubCategory = 0;
                }
                DataVewBag(GetId);
                return View(GetId);
            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
        [HttpPost]
        public ActionResult EditLiquidation(Liquidation liquidation)
        {
            try
            {
                LoadMenu();
                DataVewBag(liquidation);
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    if(liquidation != null)
                    {
                        if (liquidation.idCategory == 3)
                        {
                            liquidation.IdSubCategory = 0;
                        }
                        _liquidationRepository.Update(liquidation);
                        ViewBag.Message = "Liquidation ha Actualizado Correctamente";
                        ViewBag.Success = true;
                    }                       
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            return View(liquidation);
        }
        public ActionResult DetailsLiquidation(int id = 0)
        {
            LoadMenu();
            var liquidation = _liquidationRepository.GetByID(id);
          
            DataVewBag(liquidation);
            return View(liquidation);
        }
        // GET: Liquidation
        public ActionResult Index()
        {
            LoadMenu();
            return View();
        }

        public JsonResult GetStatelist(int IdInversor)
        {
            FacturacionEntities db = new FacturacionEntities();
            db.Configuration.ProxyCreationEnabled = false;
            List<PortFolios> portFolios = db.PortFolios.Where(p => p.IdInversor == IdInversor).ToList();
            return Json(portFolios, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Deletes(int id = 0)
        {
            var liquidation = _liquidationRepository.GetByID(id);
            _liquidationRepository.Delete(liquidation);
            bool success = true;


            return Json(new { success = success }, JsonRequestBehavior.AllowGet);


        }
        private bool Exist(int Idportfolio, int IdInversor, int IdprojectManager, int Idcategory)
        {
            var retu = _liquidationRepository.Get().Where(x => x.IdPortfolio == Idportfolio && x.IdInversor == IdInversor && x.IdProjectManager == IdprojectManager && x.idCategory == Idcategory).Count() > 0;
            return retu;
        }
        private void DataVewBag(Liquidation liquidation)
        {

            if (liquidation == null) { liquidation = new Liquidation(); }
           
           
            var categorySelected = liquidation.idCategory;
            var inversorSelected = liquidation.IdInversor;
            var portfolioSelected = liquidation.IdPortfolio;
            var tarifaSelected = liquidation.IdTarifa;
          

            var Owner = _ownersrepository.Get().Select(p => p.idCompany).Distinct().ToList();
            var companies = _repositoryCompanies.Get().Where(x => Owner.Contains(x.idCompany));

            var Team = _repositoryTeams.Get().Where(x => x.idPortfolio == portfolioSelected).Select(s => s.idUser).ToList();

            var Owner1 = _ownersrepository.Get().Where(x => x.idCompany == inversorSelected).Select(s => s.idPortfolio).ToList();


            List<Expression<Func<CM_CoM_Companies, bool>>> whereClauseOwners = new List<Expression<Func<CM_CoM_Companies, bool>>> { o => companies.Select(c => c.idCompany).Contains(o.idCompany) };
            ViewBag.ListInversores = new SelectListHelperForRepositoryKepler<CM_CoM_Companies>("idCompany", "businessName").GenericSelectList(_repositoryCompanies, whereClauseOwners, liquidation.IdInversor);

            List<Expression<Func<PM_Portfolios, bool>>> whereClausePortfolio = new List<Expression<Func<PM_Portfolios, bool>>> { o => Owner1.Contains(o.idPortfolio) };
            ViewBag.ListPortfolios = new SelectListHelperForRepositoryKepler<PM_Portfolios>("IdPortfolio", "name", "name", "idCompany").GenericSelectList(_portfoliosrepository, whereClausePortfolio, liquidation.IdPortfolio);

            List<Expression<Func<UM_Users, bool>>> whereUsers = new List<Expression<Func<UM_Users, bool>>> { o => Team.Contains(o.idUser) && o.idRol == 9 };
            ViewBag.ListProjectManagment = new SelectListHelperForRepositoryKepler<UM_Users>("idUser", "name", "name", "IdPortfolio").GenericSelectList(_repositoryUsers, whereUsers, liquidation.IdProjectManager);

            List<Expression<Func<Tarifa, bool>>> whereTarifa = new List<Expression<Func<Tarifa, bool>>> { o => o.IdCategory == categorySelected};
            ViewBag.ListTarifa = new SelectListHelperForRepository<Tarifa>("IdTarifa", "TarifaName", "TarifaName", "IdCategory").GenericSelectList(_tarifarepository, whereTarifa, liquidation.IdTarifa);

            ViewBag.ListCategory = new SelectListHelperForRepository<Categorys>("IdCategory", "Category", "Category").GenericSelectList(_categorysrepository, categorySelected);
            ViewBag.SubCategory = new SelectList(_subCatalogrepository.Get().ToList(), "Id_Sub_Category", "Name");
            ViewBag.PerioDicity = new SelectList(_periodicitysrepository.Get().ToList(), "IdPeriodicity", "Periodicity");

           
 

        }
    }
}

