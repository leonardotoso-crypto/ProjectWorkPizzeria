using ProjectWorkPizzeria.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Dtos;

public record RigaOrdineIngredienteDto(int Id, string Name, string Tipo, decimal Prezzo);

public record RigaOrdineIngredienteCucinaDto(int Id, string Name, string Tipo);
