using BaseDatos.FacturationModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BaseDatos.Model.Repocitory
{
    public interface IGenericRepositoryKepler<TEntity>
    {
        TEntity GetByID(object id);
        IQueryable<TEntity> Get();
        void Insert(TEntity entity);
        void Guardar();
        void Delete(object id);
        void Delete(TEntity entityToDelete);
        void Update(TEntity entityToUpdate);

        IEnumerable<TEntity> Take(int numberTake, List<Expression<Func<TEntity, bool>>> filters = null);
        IEnumerable<TEntity> Take(int numberTake, List<Expression<Func<TEntity, bool>>> filters, List<OrderByHelper<TEntity>> orderByProperties);

        // IQueryable<TEntity> Get();
        IEnumerable<TEntity> Get(List<Expression<Func<TEntity, bool>>> filters);
        IEnumerable<TEntity> Get(List<Expression<Func<TEntity, bool>>> filters, List<OrderByHelper<TEntity>> orderByProperties);
    }
}
