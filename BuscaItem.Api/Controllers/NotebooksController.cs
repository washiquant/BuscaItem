using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using BuscaItem.Domain.Interfaces;
using BuscaItem.Application.Services;
using BuscaItem.Application.DTOs;
namespace BuscaItem.Api.Controllers
{
    public sealed record CadastrarNotebookRequest(
        string nomeNotebook,
        decimal LanceAtual,
        decimal ValorDeMercado
        );

    [ApiController]
    [Route("api/[controller]")]
    public class NotebooksController : ControllerBase
    {
        private readonly NotebookService _notebookService;

        public NotebooksController(NotebookService notebookService)
        {
            _notebookService = notebookService;
        }
        [HttpGet]
        public async Task<IActionResult> Listar([FromQuery]NotebookEntradaDto filtro, CancellationToken cancellationToken)
        {
            var oportunidades = await _notebookService.BuscarOportunidadesAsync(nomeNotebook, filtro,cancellationToken);
            return Ok(oportunidades);

        }
        [HttpPost]
        public IActionResult Cadastrar([FromBody] CadastrarNotebookRequest request)
        {
            try
            {
                _notebookService.BuscarOportunidadesAsync(
                    request.nomeNotebook,
                    request.LanceAtual,
                    request.ValorDeMercado
                );
                return Ok(new { Mensagem = "Oportunidade cadastrada com sucesso!" });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return BadRequest(new { Erro = ex.Message });
            }

        }
    }
}
