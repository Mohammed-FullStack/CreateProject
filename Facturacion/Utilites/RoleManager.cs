using BaseDatos.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Facturacion.Utilites
{
    public enum MyRoles
    {
        MasterAdministrator = 1,
        AssetManager = 2,
        GestorAdministrativoRE = 3,
        LoanManager = 4,
        PortfolioManager = 6,
        RealEstateManager = 7,
        Investor = 8,
        ProjectManager = 9,
        InvestorProjectManager = 14,
        ClosingManager = 11,
        FinanceController = 12,
        Director = 10,
        ComplianceManager = 18,
        LitigationManager = 19
    };

    //public class RoleManager
    //{
    //    private IRolesRepository repositoryRoles;

    //    /// <summary>
    //    /// Constructor.
    //    /// </summary>
    //    /// <param name="repositoryRoles"></param>
    //    public RoleManager(IRolesRepository repositoryRoles)
    //    {
    //        this.repositoryRoles = repositoryRoles;
    //    }

    //    /// <summary>
    //    /// Método que obtiene los roles para los cuales la empresa será un propietario de cartera.
    //    /// </summary>
    //    /// <returns></returns>
    //    public IEnumerable<int> GetCodeRolPortfolio()
    //    {
    //        var rolesPortfolio = repositoryRoles.Get().Where(r => r.ownerPortfolio == true);

    //        List<int> roles = new List<int>();
    //        foreach (var rol in rolesPortfolio)
    //        {
    //            roles.Add(rol.idRole);
    //        }

    //        return roles;
    //    }

    //    /// <summary>
    //    /// Método que comprueba que un rol es de tipo interno.
    //    /// type = 10 --> interno
    //    /// type = 20 --> externo
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public bool IsRoleInternal(int idRol)
    //    {
    //        UM_Roles rol = repositoryRoles.GetByID(idRol);
    //        return rol.type == 10;
    //    }

    //    /// <summary>
    //    /// Método que comprueba que un rol permite número de colegiado.
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public bool RoleHaveCollegiateNumber(int idRol)
    //    {
    //        UM_Roles rol = repositoryRoles.GetByID(idRol);
    //        return rol.collegiateNumber.HasValue && rol.collegiateNumber.Value;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si el rol de un usuario es un rol responsable funcional.
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public bool RoleIsFunctionalResponsible(int idRol)
    //    {
    //        UM_Roles rol = repositoryRoles.GetByID(idRol);
    //        return rol.Subordinates.Any();
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol 'project manager'
    //    /// en base de datos.
    //    /// 
    //    /// id = 9
    //    /// 
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsProjectManager(int idRol)
    //    {
    //        return idRol == GetIdRolProjectManager();
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id del rol de Project Manager.
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdRolProjectManager()
    //    {
    //        return (int)MyRoles.ProjectManager;
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id del rol de Loan Manager.
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdRolLoanManager()
    //    {
    //        return (int)MyRoles.LoanManager;
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id del rol de FinanceController.
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdRolFinanceController()
    //    {
    //        return (int)MyRoles.FinanceController;
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id del rol de InvestorProjectManager.
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdRolInvestor()
    //    {
    //        return (int)MyRoles.Investor;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado al Investor.
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsInvestor(int idRol)
    //    {
    //        return idRol == GetIdRolInvestor();
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id del rol de InvestorProjectManager.
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdRolInvestorProjectManager()
    //    {
    //        return (int)MyRoles.InvestorProjectManager;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado al Investor.
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsInvestorProjectManager(int idRol)
    //    {
    //        return idRol == GetIdRolInvestorProjectManager();
    //    }


    //    /// <summary>
    //    /// Método que devuelve el id del rol de ClosingManager.
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdRolClosingManager()
    //    {
    //        return (int)MyRoles.ClosingManager;
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id asignado en BD al Master Administrator.
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdMasterAdministrator()
    //    {
    //        return (int)MyRoles.MasterAdministrator;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado al Master Administrator.
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsMasterAdministrador(int idRol)
    //    {
    //        return idRol == GetIdMasterAdministrator();
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id asignado en BD al Compliance Manager.
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdComplianceManager()
    //    {
    //        return (int)MyRoles.ComplianceManager;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado al Compliance Manager.
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsComplianceManager(int idRol)
    //    {
    //        return idRol == GetIdComplianceManager();
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id asignado en la BD al rol Real Estate Manager (REM)
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdRealEstateManager()
    //    {
    //        return (int)MyRoles.RealEstateManager;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado a Real Estate Manager (REM).
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsRealStateManager(int idRol)
    //    {
    //        return idRol == GetIdRealEstateManager();
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id asignado en la BD al rol Gestor Administrativo RE (GARE).
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdGestorAdministrativoRE()
    //    {
    //        return (int)MyRoles.GestorAdministrativoRE;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado a Gestor Administrativo RE (GARE).
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsGestorAdministrativoRE(int idRol)
    //    {
    //        return idRol == GetIdGestorAdministrativoRE();
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id asignado en la BD al rol Loan Manager
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdLoM()
    //    {
    //        return (int)MyRoles.LoanManager;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado a Loan Manager
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsLoM(int idRol)
    //    {
    //        return idRol == GetIdLoM();
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id asignado en la BD al rol Asset Manager
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdAsM()
    //    {
    //        return (int)MyRoles.AssetManager;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado a Asset Manager
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsAsM(int idRol)
    //    {
    //        return idRol == GetIdLoM();
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id asignado en la BD al rol Loan Manager
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdLtM()
    //    {
    //        return (int)MyRoles.LitigationManager;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado a Loan Manager
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsLtM(int idRol)
    //    {
    //        return idRol == GetIdLtM();
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id asignado en la BD al rol Portfolio Manager
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdPortfolioManager()
    //    {
    //        return (int)MyRoles.PortfolioManager;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si un rol se corresponde con el id del rol asociado a Portfolio Manager
    //    /// </summary>
    //    /// <param name="idRol"></param>
    //    /// <returns></returns>
    //    public static bool IsPortfolioManager(int idRol)
    //    {
    //        return idRol == GetIdPortfolioManager();
    //    }

    //    /// <summary>
    //    /// Método que comprueba si en la cadena de roles que se pasa como parámtro hay un MasterAdministrator
    //    /// </summary>
    //    /// <param name="strRoles"></param>
    //    /// <returns></returns>
    //    public static bool RolIsMasterAdministrator(string strRoles)
    //    {
    //        if (strRoles != null)
    //        {
    //            var rolList = strRoles.Split(',');
    //            foreach (var s in rolList)
    //            {
    //                if (s.ToLower().Equals(GetIdMasterAdministrator().ToString())) return true;
    //            }
    //        }
    //        return false;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si en la cadena de roles que se pasa como parámtro hay un ComplianceManager
    //    /// </summary>
    //    /// <param name="strRoles"></param>
    //    /// <returns></returns>
    //    public static bool RolIsComplianceManager(string strRoles)
    //    {
    //        if (strRoles != null)
    //        {
    //            var rolList = strRoles.Split(',');
    //            foreach (var s in rolList)
    //            {
    //                if (s.ToLower().Equals(GetIdComplianceManager().ToString())) return true;
    //            }
    //        }
    //        return false;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si en la cadena de roles que se pasa como parámtro hay un PortfolioManager
    //    /// </summary>
    //    /// <param name="strRoles"></param>
    //    /// <returns></returns>
    //    public static bool RolIsPortFolioManager(string strRoles)
    //    {
    //        if (strRoles != null)
    //        {
    //            var rolList = strRoles.Split(',');
    //            foreach (var s in rolList)
    //            {
    //                if (s.ToLower().Equals(GetIdPortfolioManager().ToString())) return true;
    //            }
    //        }
    //        return false;
    //    }

    //    /// <summary>
    //    /// Método que devuelve el id del rol de Director.
    //    /// </summary>
    //    /// <returns></returns>
    //    public static int GetIdRolDirector()
    //    {
    //        return (int)MyRoles.Director;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si en la cadena de roles que se pasa como parámtro hay un PortfolioManager
    //    /// </summary>
    //    /// <param name="strRoles"></param>
    //    /// <returns></returns>
    //    public static bool RolIsProjectManager(string strRoles)
    //    {
    //        if (strRoles != null)
    //        {
    //            var rolList = strRoles.Split(',');
    //            foreach (var s in rolList)
    //            {
    //                if (s.ToLower().Equals(GetIdRolProjectManager().ToString())) return true;
    //            }
    //        }
    //        return false;
    //    }

    //    /// <summary>
    //    /// Método que comprueba si en la cadena de roles que se pasa como parámtro hay un PortfolioManager
    //    /// </summary>
    //    /// <param name="strRoles"></param>
    //    /// <returns></returns>
    //    public static bool RolIsLoanManager(string strRoles)
    //    {
    //        if (strRoles != null)
    //        {
    //            var rolList = strRoles.Split(',');
    //            foreach (var s in rolList)
    //            {
    //                if (s.ToLower().Equals(GetIdRolLoanManager().ToString())) return true;
    //            }
    //        }
    //        return false;
    //    }


    //}
}