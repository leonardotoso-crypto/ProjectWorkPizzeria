using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectWorkPizzeria.Core.Entities;

namespace ProjectWorkPizzeria.Infrastricture.Context.Configurations;

public class OrdineConfiguration : IEntityTypeConfiguration<Ordine>
{
    public void Configure(EntityTypeBuilder<Ordine> builder)
    {
        builder.ToTable("ORDINE", t =>
        {
            t.HasCheckConstraint("CK_Ordine_Stato", "stato IN ('Aperto', 'Completato', 'Annullato', 'Pagato')");
            t.HasCheckConstraint("CK_Ordine_Stato_Data",
                "(stato IN ('Aperto', 'Completato') AND data_ora_chiusura IS NULL) OR (stato IN ('Annullato', 'Pagato') AND data_ora_chiusura IS NOT NULL)");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.Tavolo_Id)
            .HasColumnName("tavolo_id")
            .IsRequired();

        builder.Property(x => x.Coperti)
            .HasColumnName("coperti")
            .IsRequired();

        builder.Property(x => x.Data_Ora_Apertura)
            .HasColumnName("data_ora_apertura")
            .HasColumnType("datetime2")
            .IsRequired();

        builder.Property(x => x.Data_Ora_Chiusura)
            .HasColumnName("data_ora_chiusura")
            .HasColumnType("datetime2")
            .IsRequired(false);

        builder.Property(x => x.Stato)
            .HasColumnName("stato")
            .IsUnicode(false)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Totale)
            .HasColumnName("totale")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.HasOne(x => x.Tavolo)
            .WithMany(x => x.Ordini)
            .HasForeignKey(x => x.Tavolo_Id)
            .OnDelete(DeleteBehavior.NoAction); 
    }
}