using Microsoft.EntityFrameworkCore;
using ApiDeTeste2.Domain.Entities;

namespace ApiDeTeste2.Infrastructure.Context
{
    public class ApiDeTeste2DbContext : DbContext
    {
		public ApiDeTeste2DbContext(DbContextOptions<ApiDeTeste2DbContext> options) : base(options)
		{

		}


        public DbSet<Pessoa> Pessoa { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApiDeTeste2DbContext).Assembly);
        }
    }
}
