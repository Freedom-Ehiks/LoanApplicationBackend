using Loans.Models;
using Microsoft.EntityFrameworkCore;
using Wize.Model.User.cs;

namespace Wize.DataContext
{
    public class AppDbContext:DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<CustomerApplication> Customers { get; set; }
        public DbSet<LoanApplication> Loans { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
