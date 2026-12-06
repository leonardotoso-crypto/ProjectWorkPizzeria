using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Dtos;

public record RigaOrdineDto(int id, string NomeArticolo, int IdArticolo, decimal Prezzo, List<RigaOrdineIngredienteDto> AggiunteERimozioni);
