namespace br.fgv;

/// <summary>
/// Contrato do serviço de ordenação de livros.
/// </summary>
public interface IBooksOrderer
{
    /// <summary>
    /// Ordena o conjunto de livros de acordo com os critérios configurados.
    /// </summary>
    /// <param name="books">Conjunto de livros a ordenar.</param>
    /// <returns>Conjunto de livros ordenado.</returns>
    IEnumerable<Book> Order(IEnumerable<Book> books);
}
