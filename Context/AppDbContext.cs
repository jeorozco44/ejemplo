using ComoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ComoApi.Context
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }
        public DbSet<TodoItem> TodoItems { get; set; }
    }
}
