namespace ProjectWorkPizzeria.Core.Entities;

public class Riga_Ordine_Ingrediente
{
    public int Id { get; set; }
    public int Riga_Ordine_Id { get; set; }
    public int Ingrediente_Id { get; set; }
    public string Tipo { get; set; } = null!;
    public decimal Prezzo_Applicato { get; set; }

    public Riga_Ordine RigaOrdine { get; set; } = null!;
    public Ingrediente Ingrediente { get; set; } = null!;
}
