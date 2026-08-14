using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class PartidaEntityConfiguration : IEntityTypeConfiguration<Partida>
    {
        public void Configure(EntityTypeBuilder<Partida> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("Partidas");
            #endregion

            #region Property configurations
            builder.Property(p => p.Jugador1Id).IsRequired().HasMaxLength(450);
            builder.Property(p => p.Jugador2Id).IsRequired().HasMaxLength(450);
            builder.Property(p => p.Estado).IsRequired();
            builder.Property(p => p.TurnoActualUserId).HasMaxLength(450);
            builder.Property(p => p.GanadorId).HasMaxLength(450);
            builder.Property(p => p.FechaInicio).IsRequired();
            builder.Property(p => p.ConfiguracionCompleta1).IsRequired();
            builder.Property(p => p.ConfiguracionCompleta2).IsRequired();
            #endregion

            #region Relationships
            builder.HasMany<Barco>(p => p.Barcos)
                .WithOne(b => b.Partida)
                .HasForeignKey(b => b.PartidaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany<Ataque>(p => p.Ataques)
                .WithOne(a => a.Partida)
                .HasForeignKey(a => a.PartidaId)
                .OnDelete(DeleteBehavior.Cascade);
            #endregion
        }
    }
}