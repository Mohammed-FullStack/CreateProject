using BaseDatos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.Models
{
    public class MenuModel
    {
        public int _Id { get; set; }
        public string _Name { get; set; }
        public string _Descripcion { get; set; }
        public string _Url { get; set; }
        public Nullable<int> _IdFather { get; set; }
        public virtual ICollection<MenuModel> MenuModel1 { get; set; }
        public virtual Menu MenuModel2 { get; set; }

        public MenuModel() { }

        public MenuModel(BaseDatos.Menu menu)
        {
            GetData(menu);
        }
        private bool GetData(BaseDatos.Menu menu)
        {
            if (menu != null)
            {
                _Id = menu.Id;
                _Name = menu.Name;
                _Descripcion = menu.Descripcion;
                _IdFather = menu.IdFather;
                _Url = menu.Url;
                
                return true;
            }
            return false;
        }

        public static List<MenuModel> GetMenu()
        {
            List<MenuModel> menu = new List<MenuModel>();

            new BaseDatos.FacturacionEntities().Menu.ToList().ForEach(m => menu.Add(new MenuModel(m)));
            List<MenuModel> menu1 = menu.Distinct(new MenuEqualityComparer()).ToList();

            menu = menu1.Where(x => x._IdFather == null).ToList();
            menu1 = menu1.Where(x => x._IdFather != null).ToList();
            foreach (MenuModel m in menu)
            {
                m.MenuModel1 = menu1.Where(x => x._IdFather == m._Id).ToList();                
            }

            foreach (var item in menu)
            {
                foreach (var item1 in item.MenuModel1)
                {
                    item1.MenuModel1 = menu1.Where(x => x._IdFather == item1._Id).ToList();
                }
            }


            return menu;

        }

        public class MenuEqualityComparer : IEqualityComparer<MenuModel>
        {
            public bool Equals(MenuModel x, MenuModel y)
            {
                return x._Id == y._Id;
            }

            public int GetHashCode(MenuModel obj)
            {
                return obj._Id;
            }


        }
    }
}
