using Microsoft.EntityFrameworkCore;

namespace secret_sharing.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        /*protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlite("Data Source=E:\\Munka\\Attrecto\\Projects\\secret-sharing\\db\\secret-sharing_db.db");*/
    }
}
