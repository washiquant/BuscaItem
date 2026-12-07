using System;
using System.Collections.Generic;
using System.Text;
using BuscaItem.Application.DTOs;

namespace BuscaItem.Application.Interfaces
{

    public  interface IBuscaNotebookService
    {
        Task<IReadOnlyList<NotebookIntermedarioDto>> BuscarNotebooksAsync(NotebookEntradaDto filtro, CancellationToken cancellationToken = default);

    }
}
