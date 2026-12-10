using System;
using System.Collections.Generic;
using System.ComponentModel;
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
            var retornoBuscaNotebook = await _buscaNotebook.BuscarNotebooksAsync(notebookEntrada,cancellationToken);
            foreach (var item in retornoBuscaNotebook)
            {
                try
                {
                    Notebook notebook1 = new Notebook(item.Nome, item.LanceAtual, item.ValordeMercado);

                    var resultadoLucroPotencial = notebook1.LucroPotencial();

                    if ((resultadoLucroPotencial > 0) && ( notebookEntrada.ValorMaximoLance <= 0 || notebook1.LanceAtual <= notebookEntrada.ValorMaximoLance) && ( !notebookEntrada.LucroMinimoDesejado.HasValue|| resultadoLucroPotencial >= notebookEntrada.LucroMinimoDesejado.Value) && (string.IsNullOrWhiteSpace(notebookEntrada.NomeProcurado) || notebook1.NomeNotebook.Contains(notebookEntrada.NomeProcurado, StringComparison.OrdinalIgnoreCase)))
                    {
                        NotebookSaidaDto notebookSaida1 = new NotebookSaidaDto(item.Nome, item.LanceAtual, item.UltimoDiaDeLance, resultadoLucroPotencial, item.Leiloeiro);

                        listaNotebooks.Add(notebookSaida1);

                    }
                }
                catch (ArgumentOutOfRangeException)
                {
                    
                }
            }
            return listaNotebooks;
        }
        

    }
    
}
