using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectWorkPizzeria.Core.Entities;

namespace ProjectWorkPizzeria.Infrastricture.Context.Configurations;

public class ArticoloConfiguration : IEntityTypeConfiguration<Articolo>
{
    public void Configure(EntityTypeBuilder<Articolo> builder)
    {
        builder.ToTable("ARTICOLO", t =>
        {
            t.HasCheckConstraint("CK_Articolo_Tipo", "tipo IN ('Pizza', 'Bevanda')");
            t.HasCheckConstraint("CK_Articolo_Sottotipo",
                "(sotto_tipo IN ('Classica', 'Rossa', 'Bianca') AND tipo IN ('Pizza')) OR (sotto_tipo IN ('Alcolica','NonAlcolica','Calda') AND tipo IN ('Bevanda'))");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.Nome)
            .HasColumnName("nome")
            .IsUnicode(false)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Prezzo_Base)
            .HasColumnName("prezzo_base")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .IsUnicode(false)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Sotto_Tipo)
            .HasColumnName("sotto_tipo")
            .IsUnicode(false)
            .HasMaxLength(20)
            .IsRequired();
    }
}