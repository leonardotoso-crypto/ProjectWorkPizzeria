using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectWorkPizzeria.Core.Application.Articolo.Dtos;

public record ArticoloDto(int Id, string Nome, decimal Prezzo);
