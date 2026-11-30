using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Microsoft.AspNetCore.Mvc;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

[ApiController]
[Route("provas")]
[Tags("Provas")]
public class ProvasController : ControllerBase
{
    private readonly ServicoGeradorProva _servicoGerador;
    private readonly ServicoConsultaProva _servicoConsulta;

    public ProvasController(ServicoGeradorProva servicoGerador, ServicoConsultaProva servicoConsulta)
    {
        _servicoGerador = servicoGerador;
        _servicoConsulta = servicoConsulta;
    }

    /// <summary>RF04 — Gera uma prova sorteando questões da disciplina e dos conteúdos informados.</summary>
    [HttpPost]
    [ProducesResponseType<ProvaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public ActionResult<ProvaDto> Gerar(GeracaoProvaDto dados)
    {
        var prova = _servicoGerador.GerarProva(dados);
        return CreatedAtAction(nameof(Obter), new { id = prova.Id }, prova);
    }

    /// <summary>RF05 — Consulta uma prova já gerada, com as mesmas questões e na mesma ordem.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ProvaDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<ProvaDto> Obter(int id) =>
        Ok(_servicoConsulta.ObterPorId(id));
}
