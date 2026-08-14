using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class PosicionBarcoEntityConfiguration : IEntityTypeConfiguration<PosicionBarco>
    {
        public void Configure(EntityTypeBuilder<PosicionBarco> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("PosicionesBarco");
            #endregion

            #region Property configurations
            builder.Property(p => p.BarcoId).IsRequired();
            builder.Property(p => p.Fila).IsRequired();
            builder.Property(p => p.Columna).IsRequired();
            builder.Property(p => p.Golpeada).IsRequired();
            #endregion
        }
    }
}