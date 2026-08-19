namespace br.fgv;

/// <summary>
/// Representa um livro com título, autor e ano de edição.
/// </summary>
public class Book
{
    /// <summary>
    /// Título do livro.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Nome do autor do livro.
    /// </summary>
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>
    /// Ano de edição do livro.
    /// </summary>
    public int EditionYear { get; set; }
}
