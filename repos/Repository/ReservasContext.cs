using Microsoft.EntityFrameworkCore;
using Model.Entity;

namespace Repository
{
    public class ReservasContext : DbContext
    {
        public ReservasContext(DbContextOptions<ReservasContext> options)
        : base(options)
        {
        }

        public DbSet<ReservaLaboratorio> ReservasLaboratorio => Set<ReservaLaboratorio>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // buena práctica

            modelBuilder.Entity<ReservaLaboratorio>(e =>
            {
                e.ToTable("ReservasLaboratorio");

                e.HasKey(r => r.IdReserva);

                e.Property(r => r.Laboratorio)
                 .IsRequired()
                 .HasMaxLength(100);

                e.Property(r => r.Solicitante)
                 .IsRequired()
                 .HasMaxLength(150);

                e.Property(r => r.Motivo)
                 .HasMaxLength(500);

                e.HasCheckConstraint("CK_RangoFechas", "FechaHoraFin > FechaHoraInicio");
            });
        }
    }
}
