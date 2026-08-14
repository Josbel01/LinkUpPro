using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class BarcoEntityConfiguration : IEntityTypeConfiguration<Barco>
    {
        public void Configure(EntityTypeBuilder<Barco> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("Barcos");
            #endregion

            #region Property configurations
            builder.Property(b => b.PartidaId).IsRequired();
            builder.Property(b => b.PropietarioId).IsRequired().HasMaxLength(450);
            builder.Property(b => b.Tamanio).IsRequired();
            builder.Property(b => b.FilaInicio).IsRequired();
            builder.Property(b => b.ColumnaInicio).IsRequired();
            builder.Property(b => b.Direccion).IsRequired();
            builder.Property(b => b.Hundido).IsRequired();
            #endregion

            #region Relationships
            builder.HasMany<PosicionBarco>(b => b.Posiciones)
                .WithOne(p => p.Barco)
                .HasForeignKey(p => p.BarcoId)
                .OnDelete(DeleteBehavior.Cascade);
            #endregion
        }
    }
}