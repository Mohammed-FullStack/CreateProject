using Negocio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Facturacion.Controllers
{
    public class BaseController : Controller
    {
        // GET: Base
        public ActionResult ndex()
        {
            return View();
        }
        public void LoadMenu()
        {
            LoadCurrentUser();
            ViewBag.Menu = MenuModel.GetMenu();
        }

        public void LoadCurrentUser()
        {
            UsuarioModel currentUser = (UsuarioModel)Session["Usuario"];
            if( currentUser == null)
            {
                ViewBag.Menu = new List<MenuModel>();
                Response.Redirect("/Account/Login");
                //ViewBag.IsAdministrator = false;
            }
            else
            {
                ViewBag.Usuario = currentUser;
               // ViewBag.IsAdministrador = Usuario.IsAdministrador(currentUser.IdUser);
            }
        }
    }
}