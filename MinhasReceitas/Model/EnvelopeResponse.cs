namespace MinhasReceitas.Model
{
    /// <summary>
    /// Representa um envelope de resposta para casos de sucesso.
    /// Contém a resposta original e o timestamp da execução.
    /// </summary>
    /// <typeparam name="T">Tipo da resposta original.</typeparam>
    public class EnvelopeResponse<T>
        {
        /// <summary>
        /// Objeto retornado originalmente pela API.
        /// </summary>
        public T? RespostaOriginal { get; set; }
        /// <summary>
        /// Data e hora em que a resposta foi gerada.
        /// </summary>
        public DateTime? Timestamp { get; set; }
        }

    /// <summary>
    /// Representa um envelope de resposta para casos de erro.
    /// Contém a mensagem de erro e o timestamp da execução.
    /// </summary>
    public class EnvelopeError
        {
        /// <summary>
        /// Mensagem descritiva do erro ocorrido.
        /// </summary>
        public string? MensagemErro { get; set; }
        /// <summary>
        /// Data e hora em que o erro foi registrado.
        /// </summary>
        public DateTime Timestamp { get; set; }
        }

    }
