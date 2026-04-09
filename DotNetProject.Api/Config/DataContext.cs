
using Microsoft.EntityFrameworkCore;
using DotNetProject.Api.Models;
namespace DotNetProject.Api.Config
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        public DbSet<Users> users { get; set; }
    }
}