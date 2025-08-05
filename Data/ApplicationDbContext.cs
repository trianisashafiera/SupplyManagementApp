using System.Collections.Generic;
using System.Numerics;
using Microsoft.EntityFrameworkCore;
using SupplyManagementApp.Data;
using SupplyManagementApp.Models;


namespace SupplyManagementApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<Approval> Approvals { get; set; }
    }
}
