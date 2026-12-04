using Microsoft.EntityFrameworkCore;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Entities;

namespace ProjectWorkPizzeria.Infrastructure.Context;

public class MainContext : DbContext, IMainContext
{
    public MainContext(DbContextOptions options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        Console.WriteLine("OnModelCreating eseguito");
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(MainContext).Assembly);
    }

    public DbSet<Articolo> Articoli { get; set; }

    public DbSet<Articolo_Ingrediente> ArticoloIngredienti { get; set; }

    public DbSet<Ingrediente> Ingredienti { get; set; }

    public DbSet<Ordine> Ordini { get; set; }

    public DbSet<Riga_Ordine> RigheOrdine { get; set; }

    public DbSet<Riga_Ordine_Ingrediente> RigaOrdineIngredienti { get; set; }

    public DbSet<Tavolo> Tavoli { get; set; }
}
