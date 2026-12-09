using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectWorkPizzeria.Core.Entities;

namespace ProjectWorkPizzeria.Infrastricture.Context.Configurations;

public class IngredienteConfiguration : IEntityTypeConfiguration<Ingrediente>
{
    public void Configure(EntityTypeBuilder<Ingrediente> builder)
    {
        builder.ToTable("INGREDIENTE", t =>
        {
            t.HasCheckConstraint("CK_Ingrediente_Tipo", "tipo IN ('Latticino', 'Carne', 'Verdura')");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.Nome)
            .HasColumnName("nome")
            .IsUnicode(false)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Costo_Aggiunta)
            .HasColumnName("costo_aggiunta")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasColumnName("tipo")
            .IsUnicode(false)
            .HasMaxLength(20)
            .IsRequired();
    }
}
