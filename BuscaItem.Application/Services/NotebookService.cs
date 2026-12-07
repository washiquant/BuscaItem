using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BuscaItem.Application.DTOs;
using BuscaItem.Application.Interfaces;
using BuscaItem.Domain.Interfaces;
using BuscaItem.Domain.Models;
namespace BuscaItem.Application.Services
{
    public class NotebookService
    {
        private readonly IBuscaNotebookService _buscaNotebook;

        public NotebookService(IBuscaNotebookService buscaNotebook)
        {
            _buscaNotebook = buscaNotebook;
        }
        public async Task<IReadOnlyList<NotebookSaidaDto>> BuscarOportunidadesAsync(NotebookEntradaDto notebookEntrada, CancellationToken cancellationToken = default)
        {
            List<NotebookSaidaDto> listaNotebooks = new List<NotebookSaidaDto>();
            var retornoBuscaNotebook = _buscaNotebook.BuscarNotebooksAsync(notebookEntrada,cancellationToken);
            foreach (var item in listaNotebooks)
            {
                
            }
        }
        

    }
    
}
