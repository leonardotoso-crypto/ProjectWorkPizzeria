using ProjectWorkPizzeria.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Dtos;

public record RigaOrdineIngredienteDto(int Id, string Name, TipoIngredienteOrdine Tipo, decimal Prezzo);
