using Microsoft.EntityFrameworkCore;
using TODO_WEB_API.Models;

namespace TODO_WEB_API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<TodoModels> Todo { get; set; }
    }
}
