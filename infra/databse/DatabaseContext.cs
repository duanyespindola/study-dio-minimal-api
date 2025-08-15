using Microsoft.EntityFrameworkCore;
using MinimalApi.User;

namespace MinimalApi.Infra.Database;

public class DatabaseContext : DbContext
{
    private readonly IConfiguration _config = default!;

    public DatabaseContext(IConfiguration config)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
    }

    public DbSet<Admin> Admins { get; set; } = default!;
    public DbSet<MinimalApi.Veiculo.Veiculo> Veiculos { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Admin>().HasData(
            new Admin
            {
                Id = 1,
                Email = "admin@admin.com.br",
                Password = "123456",
                Profile = "admin",
            }
                
        );
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured)
            return;

        string connectionString = _config.GetConnectionString("mysql")
                    ?? throw new InvalidOperationException("Connection string 'mysql' not found in configuration.");

        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

    }
}