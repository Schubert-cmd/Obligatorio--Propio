using Microsoft.EntityFrameworkCore;
using Obligatorio.Models;

namespace Obligatorio.Data
{
    public class ObligatorioDbContext : DbContext
    {
        public ObligatorioDbContext(DbContextOptions<ObligatorioDbContext> options)
            : base(options)
        {
        }

        public DbSet<TipoEquipamiento> TipoEquipamientos => Set<TipoEquipamiento>();
        public DbSet<Evento> Eventos => Set<Evento>();
        public DbSet<Contratacion> Contrataciones => Set<Contratacion>();
        public DbSet<Pago> Pagos => Set<Pago>();
        public DbSet<CargoAdicional> CargosAdicionales => Set<CargoAdicional>();
        public DbSet<Deposito> Depositos => Set<Deposito>();
        public DbSet<Devolucion> Devoluciones => Set<Devolucion>();
        public DbSet<DetalleContratacion> DetallesContratacion => Set<DetalleContratacion>();
        public DbSet<AsignacionUnidad> AsignacionesUnidad => Set<AsignacionUnidad>();
        public DbSet<Organizacion> Organizaciones => Set<Organizacion>();
        public DbSet<Empresa> Empresas => Set<Empresa>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pago>()
                .HasOne(pago => pago.Contratacion)
                .WithMany(contratacion => contratacion.Pagos)
                .HasForeignKey(pago => pago.IdContratacion);

            modelBuilder.Entity<CargoAdicional>()
                .HasOne(cargo => cargo.Contratacion)
                .WithMany(contratacion => contratacion.CargosAdicionales)
                .HasForeignKey(cargo => cargo.IdContratacion);

            modelBuilder.Entity<Devolucion>()
                .HasOne(devolucion => devolucion.Deposito)
                .WithMany()
                .HasForeignKey(devolucion => devolucion.IdDeposito)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleContratacion>()
                .HasOne(detalle => detalle.Contratacion)
                .WithMany(contratacion => contratacion.DetallesContratacion)
                .HasForeignKey(detalle => detalle.IdContratacion)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
