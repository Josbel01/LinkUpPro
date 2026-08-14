using LinkUpPro.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkUpPro.Infrastructure.Persistence.EntityConfigurations
{
    public class AmistadEntityConfiguration : IEntityTypeConfiguration<Amistad>
    {
        public void Configure(EntityTypeBuilder<Amistad> builder)
        {
            #region Basic configuration
            builder.HasKey(x => x.Id);
            builder.ToTable("Amistades");
            #endregion

            #region Property configurations
            builder.Property(a => a.UsuarioUnoId).IsRequired().HasMaxLength(450);
            builder.Property(a => a.UsuarioDosId).IsRequired().HasMaxLength(450);
            builder.Property(a => a.Estado).IsRequired();
            builder.Property(a => a.FechaCreacion).IsRequired();
            #endregion

            #region Indexes
            // Solo puede existir una relacion de amistad entre dos usuarios
            builder.HasIndex(a => new { a.UsuarioUnoId, a.UsuarioDosId }).IsUnique();
            #endregion
        }
    }
}