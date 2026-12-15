using System;
using System.Net.Http;
using System.Collections.Generic;
using BuscaItem.Application;
using BuscaItem.Application.DTOs;
using BuscaItem.Application.Interfaces;
namespace BuscaItem.Infrastructure.Services
{
    public class SuperbidScraperService : IBuscaNotebookService
    {
        private readonly HttpClient _httpClient;
        public  SuperbidScraperService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<IReadOnlyList<NotebookIntermedarioDto>>IBuscarNotebooksAsync(NotebookEntradaDto filtro, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();

        }
    }
}