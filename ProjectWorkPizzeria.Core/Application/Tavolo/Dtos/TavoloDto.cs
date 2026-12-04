using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectWorkPizzeria.Core.Application.Tavolo.Dtos;

public record TavoloDto(int Id, int Numero, int Posti, string Stato);
