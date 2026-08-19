namespace br.fgv;

/// <summary>
/// Critério de ordenação, composto por uma propriedade do livro e sua direção.
/// </summary>
public class SortCriterion
{
    /// <summary>
    /// Nome da propriedade do livro a ser ordenada.
    /// </summary>
    public string Property { get; set; } = string.Empty;

    /// <summary>
    /// Direção da ordenação.
    /// </summary>
    public SortDirection Direction { get; set; }
}
