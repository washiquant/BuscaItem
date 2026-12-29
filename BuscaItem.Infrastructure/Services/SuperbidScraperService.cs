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

       
        public async Task<IReadOnlyList<NotebookIntermedarioDto>>BuscarNotebooksAsync(NotebookEntradaDto filtro, CancellationToken cancellationToken)
        {
            var response = await _httpClient.GetAsync("https://offer-query.superbid.net/seo/offers/?locale=pt_BR&portalId=[2,15]&requestOrigin=marketplace&timeZoneId=America%2FSao_Paulo&preOrderBy=orderByFirstOpenedOffersAndSecondHasPhoto&filter=&keyword=notebook&orderBy=score:desc&searchType=opened&urlSeo=https://www.superbid.net/busca/notebook", cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                return Array.Empty<NotebookIntermedarioDto>();
            }
            else
            {
                throw new HttpRequestException("Falha na SuperBid");
            }



        }
    }
}