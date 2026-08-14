using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class ReaccionEntityConfiguration : IEntityTypeConfiguration<Reaccion>
    {
        public void Configure(EntityTypeBuilder<Reaccion> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("Reacciones");
            #endregion

            #region Property configurations
            builder.Property(r => r.UsuarioId).IsRequired().HasMaxLength(450);
            builder.Property(r => r.PublicacionId).IsRequired();
            builder.Property(r => r.TipoReaccion).IsRequired();
            builder.Property(r => r.FechaCreacion).IsRequired();
            #endregion

            #region Indexes
            // Un usuario solo puede tener una reaccion por publicacion
            builder.HasIndex(r => new { r.UsuarioId, r.PublicacionId }).IsUnique();
            #endregion
        }
    }
}