namespace MinhasReceitas.Middleware
{
    /// <summary>
    /// Middleware responsável por capturar e tratar exceções não tratadas
    /// durante o processamento das requisições HTTP.
    /// Ele registra informações detalhadas do erro e retorna uma resposta 500.
    /// </summary>
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        /// <summary>
        /// Construtor do middleware que recebe o próximo delegate da pipeline.
        /// </summary>
        /// <param name="next">Delegate que representa o próximo middleware na cadeia.</param>
        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        /// <summary>
        /// Método responsável por interceptar a requisição, executar o próximo middleware
        /// e capturar exceções não tratadas, registrando detalhes do erro.
        /// </summary>
        /// <param name="context">Contexto HTTP da requisição atual.</param>
        /// <returns>Tarefa assíncrona representando a execução do middleware.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro na Aplicação");
                Console.WriteLine($"Caminho: {context.Request.Path}");
                Console.WriteLine($"Mensagem: {ex.Message}");
                Console.WriteLine(ex.StackTrace);

                context.Response.StatusCode = 500;
                await context.Response.WriteAsync($"Erro interno ao processar a requisição.{ex}");
            }
        }
    }
}
