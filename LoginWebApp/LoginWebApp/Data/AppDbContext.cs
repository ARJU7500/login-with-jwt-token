using LoginWebApp.Entites;
using Microsoft.EntityFrameworkCore;

namespace LoginWebApp.Data
{
    public class AppDbContext : DbContext
    {
        //=============costructer===========================
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        //============register both entity Employee and User====================
        public DbSet<User> AccountUsers { get; set; }
        public DbSet<Employee> employees { get; set; }

    }
}
