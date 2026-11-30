namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

/// <summary>
/// Configuração da documentação da API: o .NET gera a descrição OpenAPI e o Swagger UI
/// desenha a tela para testar as rotas pelo navegador.
/// </summary>
public static class DocumentacaoDaApi
{
    private const string EnderecoDoDocumento = "/openapi/v1.json";

    public static IServiceCollection AdicionarDocumentacao(this IServiceCollection servicos) =>
        servicos.AddOpenApi(opcoes =>
        {
            opcoes.AddDocumentTransformer((documento, _, _) =>
            {
                documento.Info.Title = "API de cadastro de questões e geração de provas";
                documento.Info.Description = "Projeto final de Programação Orientada a Objeto 2 (FSG).";
                return Task.CompletedTask;
            });
            opcoes.AddSchemaTransformer<ExemplosDaDocumentacao>();
        });

    public static void UsarDocumentacao(this WebApplication app)
    {
        app.MapOpenApi(EnderecoDoDocumento);
        app.UseSwaggerUI(opcoes => opcoes.SwaggerEndpoint(EnderecoDoDocumento, "Gerador de Provas"));
    }
}
