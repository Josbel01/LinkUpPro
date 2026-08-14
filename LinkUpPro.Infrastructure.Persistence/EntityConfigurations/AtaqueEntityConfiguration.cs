using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class AtaqueEntityConfiguration : IEntityTypeConfiguration<Ataque>
    {
        public void Configure(EntityTypeBuilder<Ataque> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("Ataques");
            #endregion

            #region Property configurations
            builder.Property(a => a.PartidaId).IsRequired();
            builder.Property(a => a.AtacanteId).IsRequired().HasMaxLength(450);
            builder.Property(a => a.Fila).IsRequired();
            builder.Property(a => a.Columna).IsRequired();
            builder.Property(a => a.Acertado).IsRequired();
            builder.Property(a => a.FechaAtaque).IsRequired();
            #endregion

            #region Indexes
            // Un atacante no puede atacar la misma celda dos veces en la misma partida
            builder.HasIndex(a => new { a.PartidaId, a.AtacanteId, a.Fila, a.Columna })
                .IsUnique();
            #endregion
        }
    }
}