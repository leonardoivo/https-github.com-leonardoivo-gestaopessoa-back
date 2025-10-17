using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using ApiDeTeste2.Infrastructure.Interfaces;
using ApiDeTeste2.Domain;
using ApiDeTeste2.Infrastructure.Context;
using ApiDeTeste2.Domain.Entities;


namespace ApiDeTeste2.Infrastructure.Repositories
{
    public abstract class BaseRepository<TModel> : IBaseRepository<TModel> where TModel : BaseModel, new()
    {
        protected readonly ApiDeTeste2DbContext Db;
        protected readonly DbSet<TModel> DbSet;

        protected BaseRepository(ApiDeTeste2DbContext context)
        {
            Db = context;
            DbSet = Db.Set<TModel>();
        }

        public virtual async Task Criar(TModel model)
        {
            try
            {
                DbSet.Add(model);
                await SaveChanges();
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public virtual async Task Alterar(TModel model)
        {
            DbSet.Update(model);
            await SaveChanges();
        }

        public async Task<int> SaveChanges()
        {
            return await Db.SaveChangesAsync();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Db?.Dispose();
            }
        }
    }
}
