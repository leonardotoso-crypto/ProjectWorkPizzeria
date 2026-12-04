namespace ProjectWorkPizzeria.Core.Entities;

public class Articolo_Ingrediente
{
    public int Articolo_Id { get; set; }
    public int Ingrediente_Id { get; set; }

    public Articolo Articolo { get; set; } = null!;
    public Ingrediente Ingrediente { get; set; } = null!;
}
