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
    public class TarifaMagnamentController : BaseController
    {
        private TarifaMagnamentRepository _tarifaManagmentRepository;
        private GenericRepository<Inversores> _inversorRepository;
        //private GenericRepository<ProjectManagers> _projectManagersrepository;
        private GenericRepository<Tarifa> _tarifarepository;
        //private GenericRepository<Reference> _referncerepository;
        //private GenericRepository<Periodicitys> _periodicitysrepository;
        private GenericRepository<PortFolios> _portFoliosrepository;
        private GenericRepository<Categorys> _categorysrepository;


        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        private GenericRepositoryKepler<UM_Users> _repositoryUsers;
        private GenericRepositoryKepler<PM_Teams> _repositoryTeams;
        public TarifaMagnamentController()
        {
            _tarifaManagmentRepository = new TarifaMagnamentRepository(new FacturacionEntities());
            _inversorRepository = new GenericRepository<Inversores>(new FacturacionEntities());
            //_projectManagersrepository = new GenericRepository<ProjectManagers>(new FacturacionEntities());
            _tarifarepository = new GenericRepository<Tarifa>(new FacturacionEntities());
            //_referncerepository = new GenericRepository<Reference>(new FacturacionEntities());
            //_periodicitysrepository = new GenericRepository<Periodicitys>(new FacturacionEntities());
            _portFoliosrepository = new GenericRepository<PortFolios>(new FacturacionEntities());
            _categorysrepository = new GenericRepository<Categorys>(new FacturacionEntities());


            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
            _repositoryUsers = new GenericRepositoryKepler<UM_Users>(new keplerEntities());
            _repositoryTeams = new GenericRepositoryKepler<PM_Teams>(new keplerEntities());
        }




        // GET: TarifaMagnament
        public ActionResult Index()
        {
            LoadMenu();
            //List <TarifaMagnamentModel> tarifaMagnamentModel = TarifaMagnamentModel.ListaTarifaMagnament();
            //  var tarifaMagnamentModel = _tarifaManagmentRepository.Get().ToList();

            var tarfiManagment = _tarifaManagmentRepository.Get().ToList();

            foreach (var tarimang in tarfiManagment)
            {
                tarimang.InversorName = _repositoryCompanies.Get().Where(c => c.idCompany == tarimang.IdInversor).SingleOrDefault().businessName;
                tarimang.PortfolioName = _portfoliosrepository.Get().Where(p => p.idPortfolio == tarimang.IdPortfolio).SingleOrDefault().name;

            }

            return View(tarfiManagment);
        }

        [HttpGet]
        public ActionResult Add(int id = 0)
        {
            LoadMenu();
            var tarifaManagment = new TarifaManagment();
            LoadViewBag(tarifaManagment);
            return View();
        }


        [HttpPost]
        public ActionResult Add(TarifaManagment tarifaMagnamentModel)
        {
            LoadMenu();
            LoadViewBag(tarifaMagnamentModel);
            try
            {
                ViewBag.Success = false;
                if (ModelState.IsValid)
                {
                    var isExist = Exist(tarifaMagnamentModel.IdInversor, tarifaMagnamentModel.IdPortfolio, tarifaMagnamentModel.IdCategory, tarifaMagnamentModel.Reference);
                    if (isExist)
                    {
                        ViewBag.Message = "Existe este registro";
                    }
                    //var isExistTarifa = ExistTarifa(tarifaMagnamentModel.Tarifa.TarifaName);
                    //if(isExistTarifa)
                    //{
                    //    ViewBag.Message = "Existe este Tarifa";
                    //}
                    else
                    {
                        if (tarifaMagnamentModel.FeeTypeSelected == "Euro")
                        {
                            var r = tarifaMagnamentModel.Base * tarifaMagnamentModel.Fee;
                            tarifaMagnamentModel.FeePorcentaje = null;
                            tarifaMagnamentModel.IsSelectedEuro = true;
                        }
                        else
                        {
                            var r = (tarifaMagnamentModel.Base * tarifaMagnamentModel.FeePorcentaje) / 100 + 1;
                            tarifaMagnamentModel.Fee = null;
                            tarifaMagnamentModel.IsSelectedEuro = false;
                        }


                        _tarifaManagmentRepository.Insert(tarifaMagnamentModel);
                        ModelState.Clear();
                        ViewBag.Message = "Tatifa Managment Ha Guardado Correctamente";
                        ViewBag.Success = true;

                    }


                    ModelState.Clear();
                }
            }


            catch (ValidationException excepcion)
            {
                excepcion.AddModelError(this.ModelState);
            }


            return View(tarifaMagnamentModel);

        }

        [HttpGet]
        public ActionResult Edit(int id = 0)
        {
            LoadMenu();

            var edit = _tarifaManagmentRepository.GetByID(id);
            edit.IsSelectedEuro = (edit.Fee != null && edit.Fee != 0);
            LoadViewBag(edit);
            return View(edit);
        }
        [HttpPost]
        public ActionResult Edit(TarifaManagment tarifaMagnamentModel)
        {
            LoadMenu();
            LoadViewBag(tarifaMagnamentModel);
            try
            {

                ViewBag.Success = false;
                if (ModelState.IsValid)
                {



                    var tarifaDb = _tarifarepository.GetByID(tarifaMagnamentModel.IdTarifa);
                    tarifaDb.TarifaName = tarifaMagnamentModel.Tarifa.TarifaName;
                    _tarifarepository.Update(tarifaDb);

                    _tarifaManagmentRepository.Update(tarifaMagnamentModel);


                    ViewBag.Message = "Tarifa Managment ha Guardado  Correctamente";
                    ViewBag.Success = true;

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return View(tarifaMagnamentModel);
        }
        public ActionResult Deletes(int id = 0)
        {
            var tarifaManagment = _tarifaManagmentRepository.GetByID(id);
            _tarifaManagmentRepository.Delete(tarifaManagment);
            bool success = true;


            return Json(new { success = success }, JsonRequestBehavior.AllowGet);


        }
        private bool Exist(int IdInversor, int Idportfolio, int Idcategory, string refernce)
        {
            var retu = _tarifaManagmentRepository.Get().Where(x => x.IdInversor == IdInversor && x.IdPortfolio == Idportfolio && x.IdCategory == Idcategory && x.Reference == refernce ).Count() > 0;
            return retu;
        }
       

        
        private bool ExistTarifa(string tarifaName)
        {
            var tarifas = _tarifarepository.Get().Where(t => t.TarifaName == tarifaName).Count() > 0;

            return tarifas;
        }
        private void LoadViewBag(TarifaManagment tarifaManagment)
        {

            if (tarifaManagment == null) { tarifaManagment = new TarifaManagment(); }
            var inversorSelected = tarifaManagment.IdInversor;
            var portfolioSelected = tarifaManagment.IdPortfolio;


            var Owner = _ownersrepository.Get().Select(p => p.idCompany).Distinct().ToList();
            var companies = _repositoryCompanies.Get().Where(x => Owner.Contains(x.idCompany));
            var Owner1 = _ownersrepository.Get().Where(x => x.idCompany == inversorSelected).Select(s => s.idPortfolio).ToList();


            List<Expression<Func<CM_CoM_Companies, bool>>> whereClauseOwners = new List<Expression<Func<CM_CoM_Companies, bool>>> { o => companies.Select(c => c.idCompany).Contains(o.idCompany) };
            ViewBag.ListInversores = new SelectListHelperForRepositoryKepler<CM_CoM_Companies>("idCompany", "businessName").GenericSelectList(_repositoryCompanies, whereClauseOwners, tarifaManagment.IdInversor);

            List<Expression<Func<PM_Portfolios, bool>>> whereClausePortfolio = new List<Expression<Func<PM_Portfolios, bool>>> { o => Owner1.Contains(o.idPortfolio) };
            ViewBag.ListPortfolios = new SelectListHelperForRepositoryKepler<PM_Portfolios>("IdPortfolio", "name", "name", "idCompany").GenericSelectList(_portfoliosrepository, whereClausePortfolio, tarifaManagment.IdPortfolio);

            ViewBag.Category = new SelectList(_categorysrepository.Get().ToList(), "IdCategory", "Category");

            ViewBag.TArifa = new SelectList(_tarifarepository.Get().ToList(), "IdTarifa", "TarifaName");

        }
    }
}