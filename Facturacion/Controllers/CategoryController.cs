using Negocio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Facturacion.Controllers
{
    public class CategoryController : BaseController
    {
        // GET: Category
        //public ActionResult Index()
        //{
        //    LoadMenu();
        //    List<CategoryModel> categories =CategoryModel.ListCategory(); 
        //    return View(categories);
        //}
        //[HttpGet]
        //public ActionResult AddEditCategory(int id = 0)
        //{
        //    LoadMenu();
        //    base.LoadCurrentUser();
        //    try
        //    {
        //        CategoryModel category = CategoryModel.GetCategory(id);
        //        return View(category);
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}
        //public ActionResult AddEditCategory(CategoryModel category)
        //{
        //    LoadMenu();
        //    base.LoadCurrentUser();
        //    try
        //    {
        //        if(ModelState.IsValid)
        //        {
        //            category.GuardarEditar();
        //            ModelState.Clear();
        //        }
                
        //        return View();
        //    }
        //    catch (Exception ex)
        //    {

        //        throw ex;
        //    }
        //}
    
    }
}