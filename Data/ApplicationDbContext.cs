using HOGNetwork.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<DataPlan> DataPlans => Set<DataPlan>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<TransactionRecord> Transactions => Set<TransactionRecord>();
    public DbSet<AdminSetting> AdminSettings => Set<AdminSetting>();
}
