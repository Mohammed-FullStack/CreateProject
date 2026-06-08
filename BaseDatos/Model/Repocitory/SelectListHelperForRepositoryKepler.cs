using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BaseDatos.Model.Repocitory
{
  public  class SelectListHelperForRepositoryKepler<T>
    {
        protected String FieldId;
        protected String FieldName;
        protected String FieldOrderBy;
        protected String FieldDependent;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="fieldId">Nombre del campo identificador de la tabla</param>
        /// <param name="fieldName">Nombre del campo con los textos</param>
        /// <param name="fieldOrderBy">Nombre del campo por el que se hace la ordenación</param>
        /// <param name="fieldDependent">Nombre del campo del que depende para buscar los datos a partir de uno ya fijado</param>
        public SelectListHelperForRepositoryKepler(String fieldId, String fieldName, String fieldOrderBy = "", String fieldDependent = "")
        {
            FieldId = fieldId;
            FieldName = fieldName;
            FieldOrderBy = fieldOrderBy;
            FieldDependent = fieldDependent;
        }


        /// <summary>
        /// Crea una lista de valores
        /// </summary>
        /// <param name="repository">Repositorio</param>
        /// <param name="whereClause">Condiciones para la búsqueda de resultados</param>
        /// <param name="itemSelected">Lista de valores seleccionados</param>
        /// <param name="groupby">Agrupado por</param>
        /// <returns></returns>
        //public MultiSelectList GenericMultipleSelectList(IGenericRepository<T> repository, List<Expression<Func<T, bool>>> whereClause, List<int> itemSelected = null, String groupby = null)
        //{
        //    var data = repository.Get(whereClause);
        //    if (!String.IsNullOrEmpty(FieldOrderBy))
        //    {
        //        data = new List<T>(data.OrderBy(o => o.GetType().GetProperty(FieldOrderBy).GetValue(o, null)));
        //    }

        //    return new MultiSelectList(data, FieldId, FieldName, groupby, itemSelected);
        //}




        ///// <summary>
        ///// Refactorización sin los adaptadores.
        ///// </summary>
        ///// <param name="repository"></param>
        ///// <param name="itemSelected"></param>
        ///// <param name="dependentSelected"></param>
        ///// <returns></returns>
        public SelectList GenericSelectList(IGenericRepositoryKepler<T> repository, int? itemSelected = 0, int? dependentSelected = 0)
        {
            var data = repository.Get().ToList();
            if ((!String.IsNullOrEmpty(FieldDependent)) && (dependentSelected > 0))
            {
                data = new List<T>(data.Where(o => o.GetType().GetProperty(FieldDependent).GetValue(o) != null && o.GetType().GetProperty(FieldDependent).GetValue(o).Equals(dependentSelected)));
            }
            if (!String.IsNullOrEmpty(FieldOrderBy))
            {
                data = new List<T>(data.OrderBy(o => o.GetType().GetProperty(FieldOrderBy).GetValue(o, null)));
            }

            return new SelectList(data, FieldId, FieldName, itemSelected);
        }


        /// <summary>
        /// Refactorización sin los adaptadores. Admite el value del combo como un string
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="itemSelected"></param>
        /// <param name="dependentSelected"></param>
        /// <returns></returns>
        public SelectList GenericSelectListString(IGenericRepositoryKepler<T> repository, string itemSelected = "", int? dependentSelected = 0)
        {
            var data = repository.Get().ToList();
            if ((!String.IsNullOrEmpty(FieldDependent)) && (dependentSelected > 0))
            {
                data = new List<T>(data.Where(o => o.GetType().GetProperty(FieldDependent).GetValue(o) != null && o.GetType().GetProperty(FieldDependent).GetValue(o).Equals(dependentSelected)));
            }
            if (!String.IsNullOrEmpty(FieldOrderBy))
            {
                data = new List<T>(data.OrderBy(o => o.GetType().GetProperty(FieldOrderBy).GetValue(o, null)));
            }

            return new SelectList(data, FieldId, FieldName, itemSelected);
        }



        /// <summary>
        /// Refactorización sin los adaptadores
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="whereClause"></param>
        /// <param name="itemSelected"></param>
        /// <returns></returns>
        public SelectList GenericSelectList(IGenericRepositoryKepler<T> repository, List<Expression<Func<T, bool>>> whereClause, int? itemSelected = 0)
        {
            var data = repository.Get(whereClause);
            if (!String.IsNullOrEmpty(FieldOrderBy))
            {
                data = new List<T>(data.OrderBy(o => o.GetType().GetProperty(FieldOrderBy).GetValue(o, null)));
            }

            return new SelectList(data, FieldId, FieldName, itemSelected);
        }


        /// <summary>
        /// Refactorización sin los adaptadores
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="whereClause"></param>
        /// <param name="itemSelected"></param>
        /// <returns></returns>
        public MultiSelectList GenericSelectListMultipleSelected(IGenericRepositoryKepler<T> repository, List<Expression<Func<T, bool>>> whereClause = null, List<int> itemSelected = null)
        {
            var data = repository.Get(whereClause);
            if (!String.IsNullOrEmpty(FieldOrderBy))
            {
                data = new List<T>(data.OrderBy(o => o.GetType().GetProperty(FieldOrderBy).GetValue(o, null)));
            }

            return new MultiSelectList(data, FieldId, FieldName, itemSelected);
        }

        /// <summary>
        /// Refactorización sin los adaptadores.
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="itemSelected"></param>
        /// <param name="dependentSelected"></param>
        /// <returns></returns>
        public SelectList GenericSelectListSelectedString(IGenericRepositoryKepler<T> repository, int? itemSelected = 0, string dependentSelected = "")
        {
            var data = repository.Get().ToList();
            if ((!String.IsNullOrEmpty(FieldDependent)) && (!String.IsNullOrEmpty(dependentSelected)))
            {
                data = new List<T>(data.Where(o => o.GetType().GetProperty(FieldDependent).GetValue(o) != null && o.GetType().GetProperty(FieldDependent).GetValue(o).Equals(dependentSelected)));
            }
            if (!String.IsNullOrEmpty(FieldOrderBy))
            {
                data = new List<T>(data.OrderBy(o => o.GetType().GetProperty(FieldOrderBy).GetValue(o, null)));
            }

            return new SelectList(data, FieldId, FieldName, itemSelected);
        }

        /// <summary>
        /// Refactorización sin los adaptadores
        /// </summary>
        /// <param name="repository"></param>
        /// <param name="whereClause"></param>
        /// <param name="itemSelected"></param>
        /// <returns></returns>
        public SelectList GenericSelectListSelectedString(IGenericRepositoryKepler<T> repository, List<Expression<Func<T, bool>>> whereClause, string itemSelected = "")
        {
            var data = repository.Get(whereClause);
            if (!String.IsNullOrEmpty(FieldOrderBy))
            {
                data = new List<T>(data.OrderBy(o => o.GetType().GetProperty(FieldOrderBy).GetValue(o, null)));
            }

            return new SelectList(data, FieldId, FieldName, itemSelected);
        }
    }
}
