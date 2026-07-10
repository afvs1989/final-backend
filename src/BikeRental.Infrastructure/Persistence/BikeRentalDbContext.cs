using BikeRental.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BikeRental.Infrastructure.Persistence;

public class BikeRentalDbContext(DbContextOptions<BikeRentalDbContext> options) : DbContext(options)
{
    public DbSet<Bicicleta> Bicicletas => Set<Bicicleta>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Estacion> Estaciones => Set<Estacion>();
    public DbSet<Alquiler> Alquileres => Set<Alquiler>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bicicleta>().HasKey(x => x.BicicletaId);
        modelBuilder.Entity<Cliente>().HasKey(x => x.ClienteId);
        modelBuilder.Entity<Estacion>().HasKey(x => x.EstacionId);

        modelBuilder.Entity<Alquiler>(e =>
        {
            e.HasKey(x => x.AlquilerId);
            e.Ignore(x => x.EstaActivo);
            e.HasOne(x => x.Cliente)
                .WithMany()
                .HasForeignKey(x => x.ClienteId);
            e.HasOne(x => x.Bicicleta)
                .WithMany()
                .HasForeignKey(x => x.BicicletaId);
        });

        base.OnModelCreating(modelBuilder);
    }
}
