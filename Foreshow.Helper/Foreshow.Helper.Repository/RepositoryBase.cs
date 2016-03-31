// --------------------------------------------------------------------------------------------------------------------
// <copyright file="RepositoryBase.cs" company="">
//   
// </copyright>
// <summary>
//   The repository base.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Foreshow.Helper.Repository
{
    #region

    using System;
    using System.Data.Entity;
    using System.Linq;
    using System.Linq.Expressions;

    using Foreshow.Helper.Model;

    #endregion

    /// <summary>
    /// The repository base.
    /// </summary>
    /// <typeparam name="C">
    /// </typeparam>
    public class RepositoryBase<C> : IDisposable
        where C : DbContext, new()
    {
        /// <summary>
        /// The _ data context.
        /// </summary>
        private C _DataContext;

        /// <summary>
        /// Gets the data context.
        /// </summary>
        public virtual C DataContext
        {
            get
            {
                if (_DataContext == null)
                {
                    _DataContext = new C();
                    AllowSerialization = true;

                    // Disable ProxyCreationDisabled to prevent the "In order to serialize the parameter, add the type to the known types collection for the operation using ServiceKnownTypeAttribute" error
                }

                return _DataContext;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether allow serialization.
        /// </summary>
        public virtual bool AllowSerialization
        {
            get
            {
                // return ((IObjectContextAdapter) _DataContext)
                // .ObjectContext.ContextOptions.ProxyCreationEnabled = false;
                return _DataContext.Configuration.ProxyCreationEnabled;
            }

            set
            {
                _DataContext.Configuration.ProxyCreationEnabled = !value;
            }
        }

        /// <summary>
        /// The dispose.
        /// </summary>
        public void Dispose()
        {
            if (DataContext != null)
            {
                DataContext.Dispose();
            }
        }

        /// <summary>
        /// The get.
        /// </summary>
        /// <param name="predicate">
        /// The predicate.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="T"/>.
        /// </returns>
        /// <exception cref="ApplicationException">
        /// </exception>
        public virtual T Get<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            if (predicate != null)
            {
                //http://stackoverflow.com/questions/926656/entity-framework-with-nolock
                //declare the transaction options
                var transactionOptions = new System.Transactions.TransactionOptions();
                //set it to read uncommited
                transactionOptions.IsolationLevel = System.Transactions.IsolationLevel.ReadUncommitted;
                //create the transaction scope, passing our options in
                using (var transactionScope = new System.Transactions.TransactionScope(
                    System.Transactions.TransactionScopeOption.Required,
                    transactionOptions)
                )

                using (DataContext)
                {
                    var value =  DataContext.Set<T>().Where(predicate).SingleOrDefault();
                    transactionScope.Complete();
                    return value;
                }
            }

            throw new ApplicationException("Predicate value must be passed to Get<T>.");
        }

        /// <summary>
        /// The get list.
        /// </summary>
        /// <param name="predicate">
        /// The predicate.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="IQueryable"/>.
        /// </returns>
        public virtual IQueryable<T> GetList<T>(Expression<Func<T, bool>> predicate) where T : class
        {
            try
            {
                return DataContext.Set<T>().Where(predicate);
            }
            catch (Exception)
            {
                // Log error
            }

            return null;
        }

        /// <summary>
        /// The get list.
        /// </summary>
        /// <param name="predicate">
        /// The predicate.
        /// </param>
        /// <param name="orderBy">
        /// The order by.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <typeparam name="TKey">
        /// </typeparam>
        /// <returns>
        /// The <see cref="IQueryable"/>.
        /// </returns>
        public virtual IQueryable<T> GetList<T, TKey>(
            Expression<Func<T, bool>> predicate, 
            Expression<Func<T, TKey>> orderBy) where T : class
        {
            try
            {
                return GetList(predicate).OrderBy(orderBy);
            }
            catch (Exception)
            {
                // Log error
            }

            return null;
        }

        /// <summary>
        /// The get list.
        /// </summary>
        /// <param name="orderBy">
        /// The order by.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <typeparam name="TKey">
        /// </typeparam>
        /// <returns>
        /// The <see cref="IQueryable"/>.
        /// </returns>
        public virtual IQueryable<T> GetList<T, TKey>(Expression<Func<T, TKey>> orderBy) where T : class
        {
            try
            {
                return GetList<T>().OrderBy(orderBy);
            }
            catch (Exception)
            {
                // Log error
            }

            return null;
        }

        /// <summary>
        /// The get list.
        /// </summary>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="IQueryable"/>.
        /// </returns>
        public virtual IQueryable<T> GetList<T>() where T : class
        {
            try
            {
                return DataContext.Set<T>();
            }
            catch (Exception)
            {
                // Log error
            }

            return null;
        }

        /// <summary>
        /// The save.
        /// </summary>
        /// <param name="entity">
        /// The entity.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public virtual OperationStatus Save<T>(T entity) where T : class
        {
            var opStatus = new OperationStatus { Status = true };

            try
            {
                opStatus.Status = DataContext.SaveChanges() > 0;
            }
            catch (Exception exp)
            {
                opStatus = OperationStatus.CreateFromException("Error saving " + typeof(T) + ".", exp);
            }

            return opStatus;
        }

        /// <summary>
        /// The update.
        /// </summary>
        /// <param name="entity">
        /// The entity.
        /// </param>
        /// <param name="propsToUpdate">
        /// The props to update.
        /// </param>
        /// <typeparam name="T">
        /// </typeparam>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public virtual OperationStatus Update<T>(T entity, params string[] propsToUpdate) where T : class
        {
            var opStatus = new OperationStatus { Status = true };

            try
            {
                DataContext.Set<T>().Attach(entity);
                opStatus.Status = DataContext.SaveChanges() > 0;
            }
            catch (Exception exp)
            {
                opStatus = OperationStatus.CreateFromException("Error updating " + typeof(T) + ".", exp);
            }

            return opStatus;
        }

        /// <summary>
        /// The execute store command.
        /// </summary>
        /// <param name="cmdText">
        /// The cmd text.
        /// </param>
        /// <param name="parameters">
        /// The parameters.
        /// </param>
        /// <returns>
        /// The <see cref="OperationStatus"/>.
        /// </returns>
        public OperationStatus ExecuteStoreCommand(string cmdText, params object[] parameters)
        {
            var opStatus = new OperationStatus { Status = true };

            try
            {
                opStatus.RecordsAffected = DataContext.Database.ExecuteSqlCommand(cmdText, parameters);
            }
            catch (Exception exp)
            {
                OperationStatus.CreateFromException("Error executing store command: ", exp);
            }

            return opStatus;
        }
    }
}