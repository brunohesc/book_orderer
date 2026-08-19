namespace br.fgv;

/// <summary>
/// Exceção lançada quando ocorre um erro no serviço de ordenação.
/// </summary>
public class OrdenacaoException : Exception
{
    /// <summary>
    /// Cria uma nova exceção de ordenação.
    /// </summary>
    /// <param name="message">Mensagem descritiva do erro.</param>
    public OrdenacaoException(string message) : base(message) { }

    /// <summary>
    /// Cria uma nova exceção de ordenação com causa interna.
    /// </summary>
    /// <param name="message">Mensagem descritiva do erro.</param>
    /// <param name="innerException">Exceção original.</param>
    public OrdenacaoException(string message, Exception innerException) : base(message, innerException) { }
}
