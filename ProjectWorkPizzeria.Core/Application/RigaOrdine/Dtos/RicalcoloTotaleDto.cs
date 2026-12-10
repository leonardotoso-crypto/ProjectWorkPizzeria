using ProjectWorkPizzeria.Core.Application.Ordine.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectWorkPizzeria.Core.Application.RigaOrdine.Dtos;

public record RicalcoloTotaleDto(decimal newTotale, RigaOrdineDto Riga);
