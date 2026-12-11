using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Dtos;

public record RigaOrdineDto(int Id, string NomeArticolo, int IdArticolo, string TipoArticolo, decimal Prezzo, string Nota, string Stato, List<RigaOrdineIngredienteDto> AggiunteERimozioni);

public record RigaOrdineCucinaDto(int Id, string NomeArticolo, string Nota, List<RigaOrdineIngredienteCucinaDto> AggiunteERimozioni);