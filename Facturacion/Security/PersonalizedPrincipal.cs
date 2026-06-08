using BaseDatos;
using Facturacion.Utilites;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Principal;
using System.Web;

namespace Facturacion.Security
{
    //public class PersonalizedPrincipal : IPrincipal
    //{
    //    public IIdentity Identity { get; private set; }

    //    public PersonalizedIdentity MyPersonalizedIdentity
    //    {
    //        get { return (PersonalizedIdentity)Identity; }

    //        set { Identity = value; }
    //    }

    //    /// <summary>
    //    /// Constructor.
    //    /// </summary>
    //    /// <param name="identity"></param>
    //    public PersonalizedPrincipal(PersonalizedIdentity identity)
    //    {
    //        MyPersonalizedIdentity = identity;
    //    }

    //    /// <summary>
    //    /// Comprueba si el rol es igual.
    //    /// </summary>
    //    /// <param name="role"></param>
    //    /// <returns></returns>
       

    //    /// <summary>
    //    /// Comprueba si el usuario tiene que cambiar la contraseña
    //    /// </summary>
    //    /// <returns>Devuelve true si tiene que cambiar la contraseña y false en otro caso</returns>
    //    public bool IsForceChangePassword()
    //    {
    //        var passworddate = MyPersonalizedIdentity.PasswordDate;
    //        var now = DateTime.Now;
    //        var rest = now - passworddate;
    //        bool dateexpiry = false;

    //        // Obtenemos del web.config el tiempo de expiración de la password.
    //        int daysToForceChangePassword;
    //        bool parseOk = int.TryParse(ConfigurationManager.AppSettings["daysToForceChangePassword"], out daysToForceChangePassword);
    //        if (!parseOk)
    //        {
    //            // Si la clave del web.config no es un número válido, asumimos por defecto 60 días.
    //            daysToForceChangePassword = 60;
    //        }

    //        if (rest != null && rest.Value.Days >= daysToForceChangePassword)
    //        {
    //            dateexpiry = true;
    //        }

    //        //bool changePass = MyPersonalizedIdentity.ForceChange.HasValue && MyPersonalizedIdentity.ForceChange.Value;
    //        bool caducatePass = MyPersonalizedIdentity.Expiry.HasValue && MyPersonalizedIdentity.Expiry.Value && dateexpiry;

    //        //return changePass || caducatePass;
    //        return caducatePass;
    //    }

    //}
}