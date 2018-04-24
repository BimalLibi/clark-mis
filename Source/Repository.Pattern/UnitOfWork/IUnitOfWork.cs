using System;
using System.Data;
using Repository.Pattern.Infrastructure;
using Repository.Pattern.Repositories;
using System.Collections;
using System.Collections.Generic;
using Repository.Infrastructure.Infrastructure;

namespace Repository.Pattern.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        int SaveChanges();
        void Dispose(bool disposing);
        IRepository<TEntity> Repository<TEntity>() where TEntity : class, IObjectState;
        void BeginTransaction(IsolationLevel isolationLevel = IsolationLevel.Unspecified);
        bool Commit();
        void Rollback();
        IEnumerable<IDomainEvent> Events { get; }
        void AddEvent(Repository.Infrastructure.Infrastructure.IDomainEvent @event);

        void ClearEvents();
    }
}