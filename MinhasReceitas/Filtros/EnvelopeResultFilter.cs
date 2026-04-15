using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using MinhasReceitas.Model;

namespace MinhasReceitas.Filtros;
/// <summary>
/// Filtro responsável por padronizar as respostas da API.
/// Ele envolve os resultados em um envelope de sucesso ou erro,
/// adicionando informações como timestamp e mensagens de erro.
/// </summary>
public class EnvelopeResultFilter : IAsyncResultFilter
{
    /// <summary>
    /// Executa o filtro após a ação gerar um resultado.
    /// Caso seja um ObjectResult, aplica o envelope de sucesso ou erro.
    /// </summary>
    /// <param name="context">Contexto da execução do resultado.</param>
    /// <param name="next">Delegate para continuar a execução do pipeline.</param>
    /// <returns>Tarefa assíncrona representando a execução do filtro.</returns>
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult objectResult)
        {
            var statusCode = objectResult.StatusCode ?? 200;

            if (statusCode >= 200 && statusCode < 300)
            {
                /// <summary>
                /// Caso de sucesso: envolve a resposta original em um objeto
                /// que contém também o timestamp da execução.
                /// </summary>
                var envelope = new EnvelopeResponse<object>
                {
                    RespostaOriginal = objectResult.Value,
                    Timestamp = DateTime.Now
                };



                context.Result = new ObjectResult(envelope)
                {
                    StatusCode = statusCode
                };
            }
            else
            {
                /// <summary>
                /// Caso de erro: retorna um envelope com mensagem de erro
                /// e timestamp da execução.
                /// </summary>
                var envelope = new EnvelopeError
                {
                    MensagemErro =  "Ocorreu um erro durante a requisição.",
                    Timestamp = DateTime.Now
                };
                context.Result = new ObjectResult(envelope)
                {
                    StatusCode = statusCode
                };
            }
        }

        await next();
    }
}
