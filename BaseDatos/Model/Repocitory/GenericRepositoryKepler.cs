using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using BaseDatos.FacturationModel;

namespace BaseDatos.Model.Repocitory
{
    public class GenericRepositoryKepler<TEntity> : IDisposable, IGenericRepositoryKepler<TEntity> where TEntity : class
    {
        internal DbContext context;
        protected DbSet<TEntity> dbSet;

        /// <summary>
        /// Constructor protegido. Sólo pueden crear instancias sus hijos.
        /// </summary>
        /// <param name="context">Contexto</param>
        public GenericRepositoryKepler(DbContext context)
        {
            this.context = context;
            dbSet = context.Set<TEntity>();
        }

        /************ Métodos públicos *********************/

        /// <summary>
        /// Método que devuelve el conjunto de entidades.
        /// </summary>
        /// <returns></returns>
        public virtual IQueryable<TEntity> Get()
        {
            return dbSet;
        }


        /**************** Dipose ********************************************/
        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public TEntity GetByID(object id)
        {
            return dbSet.Find(id);
        }

        public void Insert(TEntity entity)
        {
            dbSet.Add(entity);

            try
            {
                context.SaveChanges();
            }
            catch (DbEntityValidationException e)
            {
                Console.WriteLine(e);
            }
        }

        public void Guardar()
        {
            try
            {
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw e;
            }

        }
        public virtual IEnumerable<TEntity> Take(List<Expression<Func<TEntity, bool>>> filters = null)
        {
            IQueryable<TEntity> query = dbSet;

            if (filters != null)
                query = filters.Aggregate(query, (current, filter) => current.Where(filter));

            return query.ToList();
        }
        public void Delete(object id)
        {
            TEntity entityToDelete = GetByID(id);
            Delete(entityToDelete);
        }

        public void Delete(TEntity entityToDelete)
        {

            if (context.Entry(entityToDelete).State == EntityState.Detached)
            {
                dbSet.Attach(entityToDelete);
            }

            dbSet.Remove(entityToDelete);
            context.SaveChanges();
        }

        public void Update(TEntity entityToUpdate)
        {
            dbSet.Attach(entityToUpdate);
            context.Entry(entityToUpdate).State = EntityState.Modified;
            context.SaveChanges();
        }

        public IEnumerable<TEntity> Take(int numberTake, List<Expression<Func<TEntity, bool>>> filters = null)
        {
            if (numberTake <= 0) return null;

            IQueryable<TEntity> query = dbSet;

            /*
            Esto es equivalente a añadir los filtros con Linq.
            foreach (var filter in filters)
            {
                query = query.Where(filter);
            }
             */
            if (filters != null)
                query = filters.Aggregate(query, (current, filter) => current.Where(filter));

            // Con Linq to Objects.
            // Generamos el listado para que se apliquen los filtros.
            // var items = query.ToList();

            // Con Linq to Objects.
            // Obtenemos los elementos.
            // return items.Take(numberTake).ToList();

            // Con Linq to Entities.
            return query.Take(numberTake).ToList();
        }

        public IEnumerable<TEntity> Take(int numberTake, List<Expression<Func<TEntity, bool>>> filters, List<OrderByHelper<TEntity>> orderByProperties)
        {
            if (numberTake <= 0) return null;

            IQueryable<TEntity> query = dbSet;

            // Si se reciben filtros se aplican
            if (filters != null)
                query = filters.Aggregate(query, (current, filter) => current.Where(filter));

            // Si se reciben condiciones de ordenación se aplican
            if (orderByProperties != null)
                query = query.MultipleOrderBy(orderByProperties).AsQueryable();

            return query.Take(numberTake).ToList();
        }

        public IEnumerable<TEntity> Get(List<Expression<Func<TEntity, bool>>> filters)
        {
            IQueryable<TEntity> data = dbSet;

            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    data = data.Where(filter);
                }
            }

            return data.ToList();
        }

        public IEnumerable<TEntity> Get(List<Expression<Func<TEntity, bool>>> filters, List<OrderByHelper<TEntity>> orderByProperties)
        {
            IQueryable<TEntity> data = dbSet;

            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    data = data.Where(filter);
                }
            }

            // Si se reciben condiciones de ordenación se aplican
            if (orderByProperties != null)
                data = data.MultipleOrderBy(orderByProperties).AsQueryable();

            return data.ToList();
        }
        public virtual int Count(String groupBy, List<Expression<Func<TEntity, bool>>> filters)
        {
            if (String.IsNullOrEmpty(groupBy)) return 0;

            IQueryable<TEntity> query = dbSet;

            // Aplicamos el listado de filtros.
            if (filters != null)
            {
                query = filters.Aggregate(query, (current, filter) => current.Where(filter));
            }

            // Linq to Objects
            // Generamos el listado para que se apliquen los filtros.
            //var items = query.ToList();

            // Linq to Entities
            var items = query;

            // Al aplicar los filtros, como son independientes, se puede dar el caso
            // de que una misma entidad se repita, ya que cumple más de un filtro.
            // En este caso agrupamos todas las entidades iguales (p.e. groupBy = "id" --> clave primaria)
            // y contamos el número de veces que se repite la entidad.
            var itemsResult = from dbItem in items
                              group dbItem by groupBy into dbResult
                              select new
                              {
                                  MyKey = dbResult.Key,
                                  MyCount = dbResult.Count()
                              };

            // Como resulado tenemos un listado de objetos anónimos donde
            // en MyCount está la suma del número de elementos por grupo.
            // Sumamos dichas cantidades para obtener el resultado final.
            int totalCount = 0;
            foreach (var item in itemsResult)
            {
                totalCount += item.MyCount;
            }

            return totalCount;
        }

    
    }
}
