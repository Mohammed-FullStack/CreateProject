using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using System.Web.Security;

namespace Facturacion.Security
{
    //public class PersonalizedIdentity : IIdentity
    //{

    //    public IIdentity Identity { get; set; }

    //    public string Name { get { return Login; } }
    //    public string AuthenticationType { get { return Identity.AuthenticationType; } }
    //    public bool IsAuthenticated { get { return Identity.IsAuthenticated; } }

    //    public Int32 IdUser { get; set; }
    //    public String Login { get; set; }
    //    public String ReferenceCode { get; set; }

    //    public String Rol
    //    {
    //        get { return (IsManager) ? "Manager" + "," + _rol : _rol; }
    //        set { _rol = value; }
    //    }
    //    private string _rol;

    //    public int OnlyRol
    //    {
    //        get { return int.Parse(_rol); }
    //    }

    //    public Boolean? Expiry { get; set; }
    //    public DateTime? PasswordDate { get; set; }
    //    public String FullName { get; set; }
    //    public bool IsManager { get; private set; }
    //    public bool IsInternal { get; private set; }

    //    /// <summary>
    //    /// Constructor.
    //    /// </summary>
    //    /// <param name="identity"></param>
    //    public PersonalizedIdentity(IIdentity identity)
    //    {
    //        Identity = identity;
    //        var user = (PersonalizedMembershipUser)Membership.GetUser(Identity.Name);
    //        if (user != null)
    //        {
    //            IdUser = user.IdUser;
    //            Rol = user.Rol;
    //            Login = user.Login;
    //            ReferenceCode = user.ReferenceCode;
    //            Expiry = user.Expiry;
    //            PasswordDate = user.PasswordDate;
    //            FullName = (user.Name + " " + (user.Lastname1 + " " + user.Lastname2).Trim()).Trim();
    //            IsManager = user.IsManager;
    //            IsInternal = user.IsInternal;
    //        }
    //    }

    //    /// <summary>
    //    /// Se sobrecarga el constructor para habilitar la clase para testing. 
    //    /// </summary>
    //    public PersonalizedIdentity() { }
    //}
}