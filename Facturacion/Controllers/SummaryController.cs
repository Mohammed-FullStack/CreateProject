using BaseDatos;
using BaseDatos.Repository;
using Negocio.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using BaseDatos.Model.Repocitory;
using BaseDatos.Model;

namespace Facturacion.Controllers
{
    public class SummaryController : BaseController
    {
        private FacturacionEntities context;
        private SummaryRepository _summaryRepositorys;
        private GenericRepository<SummaryRepository> _GenericsummaryRepository;
        private GenericRepository<Boarding> _boardingrepository;
        private GenericRepositoryKepler<PM_Portfolios> _portfoliosrepository;
        private GenericRepositoryKepler<PM_Owners> _ownersrepository;
        private GenericRepositoryKepler<CM_CoM_Companies> _repositoryCompanies;
        private GenericRepositoryKepler<UM_Users> _repositoryUsers;
        private GenericRepositoryKepler<PM_Teams> _repositoryTeams;

        public SummaryController()
        {
            context = new FacturacionEntities();
   

            _summaryRepositorys = new SummaryRepository();
            _GenericsummaryRepository = new GenericRepository<SummaryRepository>(context);
            _boardingrepository = new GenericRepository<Boarding>(context);
            _portfoliosrepository = new GenericRepositoryKepler<PM_Portfolios>(new keplerEntities());
            _ownersrepository = new GenericRepositoryKepler<PM_Owners>(new keplerEntities());
            _repositoryCompanies = new GenericRepositoryKepler<CM_CoM_Companies>(new keplerEntities());
            _repositoryUsers = new GenericRepositoryKepler<UM_Users>(new keplerEntities());
            _repositoryTeams = new GenericRepositoryKepler<PM_Teams>(new keplerEntities());
        }
 

        // GET: Summary
        public ActionResult IndexSummary()
        {

            LoadMenu();

            var model = _summaryRepositorys.Get().ToList().OrderByDescending(e => e.Date);

           

            foreach (var sumam in model)
            {
                sumam.InversorName = _repositoryCompanies.Get().Where(c => c.idCompany == sumam.IdInversor).SingleOrDefault().businessName;
                sumam.PortfolioName = _portfoliosrepository.Get().Where(p => p.idPortfolio == sumam.IdPortfolio).SingleOrDefault().name;
                sumam.ProjectManagerName = _repositoryUsers.Get().Where(m => m.idUser == sumam.IdProjectManager).Select(u => (u.name + " " + u.lastname1 + " " + u.lastname2)).SingleOrDefault();
            }

            return View(model);
        }


        public ActionResult Detalles(int id = 0)
        {
            if( id !=0)
            {
                var model = _GenericsummaryRepository.GetByID(id);
                return View(model);
            }

            return View();


        }
    }
}