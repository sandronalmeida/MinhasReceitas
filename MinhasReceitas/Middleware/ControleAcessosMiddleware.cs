namespace MinhasReceitas.Middleware
{
    /// <summary>
    /// Middleware responsável por controlar e registrar acessos às requisições HTTP.
    /// Ele registra horário de início, método, endpoint, status da resposta e duração da requisição.
    /// </summary>
    public class ControleAcessosMiddleware
    {
        private readonly RequestDelegate _next;

        /// <summary>
        /// Construtor do middleware que recebe o próximo delegate da pipeline.
        /// </summary>
        /// <param name="next">Delegate que representa o próximo middleware na cadeia.</param>
        public ControleAcessosMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        /// <summary>
        /// Método responsável por interceptar a requisição, registrar informações de acesso
        /// e repassar o fluxo para o próximo middleware.
        /// </summary>
        /// <param name="context">Contexto HTTP da requisição atual.</param>
        /// <returns>Tarefa assíncrona representando a execução do middleware.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            var Inicio = DateTime.UtcNow;
            var timestampStart = Inicio.ToString("yyyy-MM-dd HH:mm:ss");
            var metodo = context.Request.Method;
            var endpoint = context.Request.Path + context.Request.QueryString;
            
            Console.WriteLine($"Hora Início: {timestampStart} |Método: {metodo} | EndPoint: {endpoint}");

            await _next(context);
            var Fim = DateTime.UtcNow;
            var timestampEnd = Fim.ToString("yyyy-MM-dd HH:mm:ss");
            var duracao = (Fim - Inicio);
            Console.WriteLine($"Hora Fim: {timestampEnd} | Status: {context.Response.StatusCode}| Duração: {duracao.TotalMilliseconds} ms");
        }
    }
}
