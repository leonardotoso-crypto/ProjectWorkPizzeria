using ProjectWorkPizzeria.Core.Application.Ordine.Commands;
using ProjectWorkPizzeria.Core.Common;
using ProjectWorkPizzeria.Core.Context;
using ProjectWorkPizzeria.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ProjectWorkPizzeria.Core.Application.RigaOrdine.Commands;

public class AddRigaOrdineChangeCommand
{

    public class Handler : IRequestHandler<AddRigaOrdineChangeCommand, int>
    {
        private readonly IMainContext _context;

        public Handler(IMainContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(AddRigaOrdineChangeCommand request, CancellationToken ct)
        {
            
        }
    }
}
