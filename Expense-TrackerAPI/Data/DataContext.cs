using Expense_TrackerAPI.Model.Domain.Users;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Expense_TrackerAPI.Data
{
    public class DataContext:DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }


        public DbSet<Login> Logins { get; set; }
        public DbSet<ForgetPassword> ForgetPassword { get; set; }
        public DbSet<OtpVerify> OtpVerify { get; set; } 
        

        public DbSet<ChangePassword> ChangePasswords { get; set; }

        public DbSet<User> Users { get; set; }
        


        }
}

