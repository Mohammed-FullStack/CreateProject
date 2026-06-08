using Facturacion.Utilites;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Negocio.Models.MenuModel;

namespace Negocio.Models
{
 public   class UsuarioModel
    {
        private BaseDatos.FacturacionEntities _Context = new BaseDatos.FacturacionEntities();
        private BaseDatos.Usuarios _Usuarios = new BaseDatos.Usuarios();

        [Key]
        public int IdUser { get; set; }
        public string usr { get; set; }
        public string Password { get; set; }

     
        public UsuarioModel()
        {

        }
        public UsuarioModel(BaseDatos.Usuarios user)
        {
            GetData(user);
        }
        private bool GetData(BaseDatos.Usuarios user)
        {
            if (user != null)
            {
                this.IdUser = user.IdUser;
                this.usr = user.usuario;
                this.Password = user.Password;

                return true;
            }
            return false;
        }
        public static bool CheckCredentials(string user, string password)
        {
            var encryptedPassword = PasswordEncrypted.EncryptUserPassword(password);
            return new BaseDatos.FacturacionEntities().Usuarios.Where(u => u.usuario == user && u.Password == password).Count() > 0;
        }
        private UsuarioModel SetUsuario(BaseDatos.Usuarios usrs)
        {
            if (usrs == null)
                usrs = new BaseDatos.Usuarios();
            _Usuarios = usrs;
            usr = usrs.usuario;
            return this;
        }
        public UsuarioModel GetUsuarioByName(string name)
        {
            BaseDatos.Usuarios usuarios = _Context.Usuarios.Where(u => u.usuario == name).FirstOrDefault();
            SetUsuario(usuarios);
            return this;
        }

        //public static bool IsAdministrador(int idUsuario)
        //{
        //    return new BaseDatos.FacturacionEntities().UsuariosRoles.Where(u => u.usuario == idUsuario && u.role == Role.Administration).Count() > 0;
        //}

        //public static List<_Menu> GetMenuByUser()
        //{
        //    List<_Menu> _Menus = new List<_Menu>();
        //    List<_Menu> menu1 = _Menus.Distinct(new MenuEqualityComparer()).ToList();

        //    _Menus = menu1.Where(x => x._IdFather == null).ToList();
        //    menu1 = menu1.Where(x => x._IdFather != null).ToList();
        //    foreach(_Menu m in _Menus)
        //    {
        //        m._Menu1 = menu1.Where(x => x._IdFather == m._Id).ToList();
        //    }
        //    return _Menus;
        //}
    }
}
