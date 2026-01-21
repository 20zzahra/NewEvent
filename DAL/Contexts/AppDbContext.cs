using Microsoft.EntityFrameworkCore;
using NewEvent.Models;
namespace NewEvent.DAL.Contexts
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Worker> Workers { get; set; }


    }
}
