using BaseDatos;
using Negocio;
using Negocio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Threading;
using System.Reflection;
using System.Configuration;
using static Facturacion.MvcApplication;
using BaseDatos.Repository;
using Facturacion.Utilites;

namespace Facturacion.Controllers
{
  
   
    public class AccountController : BaseController
    {
    
        // GET: Account
        [Authorize]
        public ActionResult Index(int activeTab = 0 )
        {
            ViewBag.TabToShow =  activeTab;
            LoadMenu();
            return View();
        }
        [HttpGet]
       
        public ActionResult Login()
        {
         
            return View(new UsuarioModel());
        }
        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(UsuarioModel model, string returnUrl)
        {
          
            ViewBag.Success = false;
            if (ModelState.IsValid)
            {
                if (UsuarioModel.CheckCredentials(model.usr, model.Password))
                {
                    
                    UsuarioModel currentUser = new UsuarioModel().GetUsuarioByName(model.usr);

                    Session["Usuario"] = currentUser;

                    FormsAuthentication.SetAuthCookie(model.usr, false);
                    if (Url.IsLocalUrl(returnUrl) && returnUrl.Length > 1 && returnUrl.StartsWith("/") && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("\\"))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Account");
                    }
                }
                else
                {
                    ViewBag.Message = "El Usuario o la contraseña no es correcto";
                }
                ViewBag.Success = true;
            }
            return View();
        }

        
        public ActionResult LogOut()
        {

            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            FormsAuthentication.SignOut();
            return RedirectToAction("Login", "Account");
        }
        public ActionResult RememberPassword()
        {
            LoadMenu();
            return View();
        }

    }
}