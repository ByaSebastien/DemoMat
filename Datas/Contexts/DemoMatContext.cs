using DemoMat.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemoMat.Datas.Contexts
{
    public class DemoMatContext : DbContext
    {

        public DbSet<User> Users => Set<User>();
        public DbSet<Product> Products => Set<Product>();

        public DemoMatContext(DbContextOptions<DemoMatContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DemoMatContext).Assembly);
        }
    }
}
