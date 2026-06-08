using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace Facturacion.Utilites.Permissions
{
    //public class PermissionsList
    //{
    //    private String _path = "~/Utilities/Permissions/PermissionsList.xml";

    //    public String Area { get; set; }
    //    public String Controller { get; set; }
    //    public List<String> Action { get; set; }
    //    public String Section { get; set; }
    //    public String Role { get; set; }
    //    public String Roles { get; set; }

    //    public PermissionsList() { }

    //    public PermissionsList(String area, String controller)
    //    {
    //        Area = area;
    //        Controller = controller;
    //        Roles = RolesByController();
    //    }

    //    public PermissionsList(String area, String controller, String role)
    //    {
    //        Area = area;
    //        Controller = controller;
    //        Role = role;
    //        Action = SearchActionsToControllerByRole();
    //    }

    //    public PermissionsList(String area, String controller, String role, String section)
    //    {
    //        Area = area;
    //        Controller = controller;
    //        Role = role;
    //        Section = section;
    //        Action = SearchActionsToControllerByRole();
    //    }

    //    /// <summary>
    //    /// Busca todas las acciones dentro de un controlador a las que tiene acceso el rol (perfil de usuario.
    //    /// </summary>
    //    /// <returns>Una lista de cadenas de texto siendo cada una una acción.</returns>
    //    private List<String> SearchActionsToControllerByRole()
    //    {
    //        try
    //        {
    //            XDocument xmlPermissions = XDocument.Load(HttpContext.Current.Server.MapPath(_path));

    //            var actions = from action in xmlPermissions.Descendants("Permission")
    //                .Where(
    //                    o =>
    //                        (String.Equals(o.Attribute("Controller").Value, Controller,
    //                            StringComparison.CurrentCultureIgnoreCase))
    //                        &&
    //                        (String.IsNullOrWhiteSpace(Area) ||
    //                         String.Equals(o.Attribute("Area").Value, Area, StringComparison.CurrentCultureIgnoreCase))
    //                        &&
    //                        (o.Attribute("Roles").Value.ToString().ToUpper().Equals("ALL") ||
    //                         o.Attribute("Roles").Value.ToString().ToUpper().Split(',').Any(x => Role.ToUpper().Split(',').Contains(x)))
    //                        &&
    //                        (String.IsNullOrEmpty(Section) ||
    //                         o.Attribute("Section").Value.ToString().ToUpper().Equals(Section.ToUpper()))
    //                )
    //                          select new
    //                          {
    //                              Value = XmlHelper.GetValueNode(action.Attribute("Action"))
    //                          };

    //            List<String> listActions = new List<string>();
    //            foreach (var action in actions)
    //            {
    //                listActions.Add(action.Value);
    //            }

    //            return listActions;
    //        }
    //        catch (Exception)
    //        {
    //            return new List<string>();
    //        }
    //    }

    //    /// <summary>
    //    /// Comprueba si un rol tiene acceso a una acción dentro de un controlador
    //    /// </summary>
    //    /// <returns>True si el rol tien permiso para ejecutar la acción y false en otro caso</returns>
    //    public bool HasRolePermission(String action)
    //    {
    //        return (Action.Contains(action));
    //    }

    //    /// <summary>
    //    /// Obtiene la lista de roles que tienen acceso a un controlador
    //    /// </summary>
    //    /// <returns>Devuelve una lista de valores separados por comas(,) que representan a cada uno de los roles con acceso al controlador</returns>
    //    private String RolesByController()
    //    {
    //        XDocument xmlPermissions = XDocument.Load(HttpContext.Current.Server.MapPath(_path));

    //        var roles = (from action in xmlPermissions.Descendants("Permission")
    //            .Where(o => (String.Equals(o.Attribute("Controller").Value, Controller, StringComparison.CurrentCultureIgnoreCase))
    //                        && (String.IsNullOrWhiteSpace(Area) || String.Equals(o.Attribute("Area").Value, Area, StringComparison.CurrentCultureIgnoreCase))
    //                        && (o.Attribute("Action") == null))
    //                     select new
    //                     {
    //                         Value = XmlHelper.GetValueNode(action.Attribute("Roles"))
    //                     }).FirstOrDefault();

    //        return (roles != null) ? roles.Value : null;
    //    }

    //    /// <summary>
    //    /// Obtiene la lista de roles que tienen acceso a un controlador
    //    /// </summary>
    //    /// <returns>Devuelve una lista de valores separados por comas(,) que representan a cada uno de los roles con acceso al controlador</returns>
    //    public String RolesToAction(String action)
    //    {
    //        XDocument xmlPermissions = XDocument.Load(HttpContext.Current.Server.MapPath(_path));

    //        var roles = (from rol in xmlPermissions.Descendants("Permission")
    //            .Where(o => (String.Equals(o.Attribute("Controller").Value, Controller, StringComparison.CurrentCultureIgnoreCase))
    //                        && (String.IsNullOrWhiteSpace(Area) || String.Equals(o.Attribute("Area").Value, Area, StringComparison.CurrentCultureIgnoreCase))
    //                        && (o.Attribute("Action") != null && String.Equals(o.Attribute("Action").Value, action, StringComparison.CurrentCultureIgnoreCase)))
    //                     select new
    //                     {
    //                         Value = XmlHelper.GetValueNode(rol.Attribute("Roles"))
    //                     }).FirstOrDefault();

    //        return (roles != null) ? roles.Value : "all";
    //    }
    //}
}