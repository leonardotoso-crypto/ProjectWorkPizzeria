using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectWorkPizzeria.Core.Application.Ordine.Dtos;

public record OrdineDto(int Id, int Tavolo, int Ospiti, decimal Totale, List<RigaOrdineDto> Articoli);

public record OrdineCucinaDto(int Id, int Tavolo, List<RigaOrdineCucinaDto> Articoli);