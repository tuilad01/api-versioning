using Microsoft.EntityFrameworkCore;

namespace api_versioning.Data
{
    public class ApiVersioningDbContext : DbContext
    {
        public ApiVersioningDbContext(DbContextOptions<ApiVersioningDbContext> options)
        : base(options)
        {

        }

        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // Use the ToTable method to set the table name to lowercase
                var tableName = entity.GetTableName();
                if (!string.IsNullOrEmpty(tableName))
                {
                    entity.SetTableName(tableName.ToLowerInvariant());
                }
            }
        }
    }
}
