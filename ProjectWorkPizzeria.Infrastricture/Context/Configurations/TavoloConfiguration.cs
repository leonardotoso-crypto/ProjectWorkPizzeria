using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectWorkPizzeria.Core.Entities;

namespace ProjectWorkPizzeria.Infrastricture.Context.Configurations;

public class TavoloConfiguration : IEntityTypeConfiguration<Tavolo>
{
    public void Configure(EntityTypeBuilder<Tavolo> builder)
    {
        builder.ToTable("TAVOLO", t =>
        {
            t.HasCheckConstraint("CK_Tavolo_Stato", "stato IN ('Libero', 'Occupato')");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.Numero)
            .HasColumnName("numero")
            .IsRequired();

        builder.Property(x => x.Posti)
            .HasColumnName("posti")
            .IsRequired();

        builder.Property(x => x.Stato)
            .HasColumnName("stato")
            .IsUnicode(false) 
            .HasMaxLength(50)
            .IsRequired();
    }
}