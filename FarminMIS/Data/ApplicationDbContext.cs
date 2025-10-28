using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FarminMIS.Models;

namespace FarminMIS.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<FarminMIS.Models.Crop> Crop { get; set; } = default!;
        public DbSet<FarminMIS.Models.CropCycle> CropCycle { get; set; } = default!;
        public DbSet<FarminMIS.Models.Employee> Employee { get; set; } = default!;
        public DbSet<FarminMIS.Models.Equipment> Equipment { get; set; } = default!;
        public DbSet<FarminMIS.Models.Expense> Expense { get; set; } = default!;
        public DbSet<FarminMIS.Models.Farm> Farm { get; set; } = default!;
        public DbSet<FarminMIS.Models.FarmField> FarmField { get; set; } = default!;
        public DbSet<FarminMIS.Models.Item> Item { get; set; } = default!;
        public DbSet<FarminMIS.Models.Livestock> Livestock { get; set; } = default!;
       
    }
}
