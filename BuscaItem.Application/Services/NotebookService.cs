using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BuscaItem.Application.DTOs;
using BuscaItem.Application.Interfaces;
using BuscaItem.Domain.Models;

using System.Security.Cryptography;



namespace BuscaItem.Application.Services
{


    public class NotebookService
    {
        private readonly IBuscaNotebookService _buscaNotebook;
        private readonly List<Notebook> _oportunidades = new();
        public NotebookService(IBuscaNotebookService buscaNotebook)
        {
            _buscaNotebook = buscaNotebook;
        }
        public async Task<IReadOnlyList<NotebookSaidaDto>> BuscarOportunidadesAsync(string nomeNotebook, NotebookEntradaDto notebookEntrada, CancellationToken cancellationToken = default)
        {
            List<NotebookSaidaDto> listaNotebooks = new List<NotebookSaidaDto>();
            var retornoBuscaNotebook = await _buscaNotebook.BuscarNotebooksAsync(notebookEntrada, cancellationToken);
            foreach (var item in retornoBuscaNotebook)
            {
                try
                {
                    Notebook notebook1 = new Notebook(item.Nome, item.LanceAtual, item.ValordeMercado, cancellationToken);

                    var resultadoLucroPotencial = notebook1.LucroPotencial();

                    if ((resultadoLucroPotencial > 0) && (notebookEntrada.ValorMaximoLance <= 0 || notebook1.LanceAtual <= notebookEntrada.ValorMaximoLance) && (!notebookEntrada.LucroMinimoDesejado.HasValue || resultadoLucroPotencial >= notebookEntrada.LucroMinimoDesejado.Value) && (string.IsNullOrWhiteSpace(notebookEntrada.NomeProcurado) || notebook1.NomeNotebook.Contains(notebookEntrada.NomeProcurado, StringComparison.OrdinalIgnoreCase)))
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
        public async Task CadastrarOportunidadesAsync(string nomeNotebook, decimal lanceAtual, decimal valorDeMercado, CancellationToken cancellationToken = default)
        {
            Notebook notebookCadastrado = new Notebook(nomeNotebook, lanceAtual, valorDeMercado, cancellationToken);
            _oportunidades.Add(notebookCadastrado);


        }

    }
}
        
   
