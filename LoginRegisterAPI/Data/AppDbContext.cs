using LoginRegisterAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace LoginRegisterAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Employee> Employees => Set<Employee>();
    }
}
