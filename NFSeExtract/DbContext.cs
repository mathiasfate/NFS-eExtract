using Microsoft.EntityFrameworkCore;

namespace NFSeExtract;

public class AppDbContext : DbContext
{
    public DbSet<Notas> Notas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        
        var connectionString = "Server=DESKTOP-8P8TV0B\\MSSQL;Database=Notas;User ID=mccgh;Password=masterkey;TrustServerCertificate=True";

        optionsBuilder.UseSqlServer(connectionString);
    }
}