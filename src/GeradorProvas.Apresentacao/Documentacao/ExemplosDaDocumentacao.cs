using System.Text.Json;
using Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Aplicacao;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Fsg.ProgramacaoOrientadaObjetos.GeradorProvas.Apresentacao;

/// <summary>
/// Coloca exemplos válidos nos corpos das requisições, para o "Try it out" do Swagger funcionar
/// sem editar nada: cadastrar o exemplo de questão e, em seguida, gerar o exemplo de prova.
/// </summary>
public class ExemplosDaDocumentacao : IOpenApiSchemaTransformer
{
    private static readonly Dictionary<Type, object> _exemplos = new()
    {
        [typeof(CadastroQuestaoDto)] = new CadastroQuestaoDto(
            "POO II",
            "SOLID",
            "Qual princípio afirma que uma classe deve ter um único motivo para mudar?",
            [
                new AlternativaCadastroDto("Princípio da Responsabilidade Única", Correta: true),
                new AlternativaCadastroDto("Princípio Aberto-Fechado", Correta: false),
                new AlternativaCadastroDto("Princípio da Inversão de Dependência", Correta: false),
            ]),
        [typeof(GeracaoProvaDto)] = new GeracaoProvaDto("Avaliação A1", "POO II", ["SOLID"], NumeroQuestoes: 1),
    };

    public Task TransformAsync(
        OpenApiSchema schema,
        OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (_exemplos.TryGetValue(context.JsonTypeInfo.Type, out var exemplo))
            schema.Examples = [JsonSerializer.SerializeToNode(exemplo, context.JsonTypeInfo.Options)!];

        return Task.CompletedTask;
    }
}
