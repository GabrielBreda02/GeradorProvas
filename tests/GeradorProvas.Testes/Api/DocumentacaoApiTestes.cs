using System.Net;
using System.Text;
using System.Text.Json;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Testes;

public class DocumentacaoApiTestes : TestesDeApi
{
    [Fact]
    public async Task Swagger_AbreATelaDeTeste()
    {
        var resposta = await Cliente.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }

    [Fact]
    public async Task OpenApi_DescreveAsRotasDoEnunciado()
    {
        var documento = await LerJson(await Cliente.GetAsync("/openapi/v1.json"));

        var rotas = documento.GetProperty("paths").EnumerateObject().Select(rota => rota.Name).Order();

        Assert.Equal(new[] { "/provas", "/provas/{id}", "/questoes", "/questoes/{id}" }, rotas);
    }

    [Fact]
    public async Task OpenApi_DocumentaOsStatusDaGeracaoDeProva()
    {
        var documento = await LerJson(await Cliente.GetAsync("/openapi/v1.json"));

        var status = documento.GetProperty("paths").GetProperty("/provas").GetProperty("post")
            .GetProperty("responses").EnumerateObject().Select(resposta => resposta.Name);

        Assert.Equal(new[] { "201", "400", "422" }, status.Order());
    }

    [Fact]
    public async Task OpenApi_ExemploDeCadastroDeQuestao_EhAceitoPelaApi()
    {
        var exemplo = await ExemploDoSchema("CadastroQuestaoDto");

        var resposta = await Cliente.PostAsync("/questoes", ComoJson(exemplo));

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
    }

    [Fact]
    public async Task OpenApi_ExemploDeGeracaoDeProva_FuncionaDepoisDeCadastrarOExemploDeQuestao()
    {
        await Cliente.PostAsync("/questoes", ComoJson(await ExemploDoSchema("CadastroQuestaoDto")));

        var resposta = await Cliente.PostAsync("/provas", ComoJson(await ExemploDoSchema("GeracaoProvaDto")));

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
    }

    private async Task<JsonElement> ExemploDoSchema(string schema)
    {
        var documento = await LerJson(await Cliente.GetAsync("/openapi/v1.json"));
        return documento.GetProperty("components").GetProperty("schemas").GetProperty(schema).GetProperty("examples")[0];
    }

    private static StringContent ComoJson(JsonElement json) =>
        new(json.GetRawText(), Encoding.UTF8, "application/json");
}
