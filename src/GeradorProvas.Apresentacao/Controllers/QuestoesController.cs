using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Microsoft.AspNetCore.Mvc;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

[ApiController]
[Route("questoes")]
[Tags("Questões")]
public class QuestoesController : ControllerBase
{
    private readonly ServicoCadastroQuestao _servicoCadastro;
    private readonly ServicoConsultaQuestao _servicoConsulta;

    public QuestoesController(ServicoCadastroQuestao servicoCadastro, ServicoConsultaQuestao servicoConsulta)
    {
        _servicoCadastro = servicoCadastro;
        _servicoConsulta = servicoConsulta;
    }

    /// <summary>RF01 — Cadastra uma questão de múltipla escolha (2 a 5 alternativas, exatamente uma correta).</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult Cadastrar(CadastroQuestaoDto dados)
    {
        var id = _servicoCadastro.Cadastrar(dados);
        return CreatedAtAction(nameof(Obter), new { id }, new { id });
    }

    /// <summary>RF02 — Consulta uma questão, com a letra da alternativa correta.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<QuestaoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<QuestaoDto> Obter(int id) =>
        Ok(_servicoConsulta.ObterPorId(id));

    /// <summary>RF03 — Lista as questões de uma disciplina, opcionalmente só de um conteúdo.</summary>
    /// <param name="disciplina">Obrigatória. Ex.: POO II</param>
    /// <param name="conteudo">Opcional. Ex.: SOLID</param>
    [HttpGet]
    [ProducesResponseType<List<QuestaoDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<List<QuestaoDto>> Listar([FromQuery] string disciplina, [FromQuery] string? conteudo) =>
        Ok(_servicoConsulta.Listar(disciplina, conteudo));
}
