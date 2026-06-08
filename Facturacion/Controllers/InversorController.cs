using BaseDatos;
using Negocio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Facturacion.Controllers
{
    public class InversorController : BaseController
    {
        // GET: Inversor
        public ActionResult Index()
        {
            LoadMenu();
            return View();
        }
       [HttpGet]
        public ActionResult AddEditInversor(int id = 0)
        {
            LoadMenu();
            base.LoadCurrentUser();
            try
            {
              
                return View(new Inversores());
            }
            catch (Exception ex)
            {

                throw ex;
            }
           
        }
        [HttpPost]
        public ActionResult AddEditInversor(Inversores inver)
        {
            LoadMenu();
            base.LoadCurrentUser();

            try
            {
                if (ModelState.IsValid)
                {
                  //  inver.GuardarEditar();
                    ModelState.Clear();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
            
            return View();
        }
    }
}