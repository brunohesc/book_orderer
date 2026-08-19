using System;
using System.Collections.Generic;
using System.Linq;

namespace br.fgv;

/// <summary>
/// Implementação do serviço de ordenação de livros.
/// </summary>
public class BooksOrderer : IBooksOrderer
{
    private readonly List<SortCriterion> _criteria;

    /// <summary>
    /// Cria uma nova instância do serviço com os critérios fornecidos.
    /// </summary>
    /// <param name="criteria">Critérios de ordenação.</param>
    public BooksOrderer(List<SortCriterion> criteria)
    {
        _criteria = criteria ?? throw new OrdenacaoException("Os critérios de ordenação não podem ser nulos.");
        Validate(criteria);
    }

    /// <summary>
    /// Ordena os livros de acordo com os critérios configurados.
    /// </summary>
    /// <param name="books">Conjunto de livros a ordenar.</param>
    /// <returns>Conjunto de livros ordenado.</returns>
    /// <exception cref="OrdenacaoException">Lançada quando o conjunto é nulo ou vazio.</exception>
    public IEnumerable<Book> Order(IEnumerable<Book> books)
    {
        if (books is null || !books.Any())
            throw new OrdenacaoException("O conjunto de livros não pode ser nulo ou vazio.");

        var ordered = books.ToList();
        if (ordered.Any(b => b is null))
            throw new OrdenacaoException("O conjunto não pode conter livros nulos.");

        ordered.Sort(new BookMultiComparer(_criteria));
        return ordered;
    }

    /// <summary>
    /// Verifica se uma propriedade de ordenação é suportada.
    /// </summary>
    /// <param name="property">Nome da propriedade.</param>
    /// <returns>True se for suportada; caso contrário, false.</returns>
    public static bool IsValidProperty(string property)
    {
        return Selectors.ContainsKey(property);
    }

    private static void Validate(List<SortCriterion> criteria)
    {
        foreach (var criterion in criteria)
        {
            if (string.IsNullOrWhiteSpace(criterion.Property))
                throw new OrdenacaoException("A propriedade de ordenação não pode ser vazia.");

            if (!IsValidProperty(criterion.Property))
                throw new OrdenacaoException(
                    $"Propriedade de ordenação inválida: '{criterion.Property}'. " +
                    "Valores válidos são 'title', 'authorName' e 'editionYear'.");
        }
    }

    private static readonly Dictionary<string, Func<Book, IComparable>> Selectors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "title", b => b.Title },
            { "authorName", b => b.AuthorName },
            { "editionYear", b => b.EditionYear }
        };

    private class BookMultiComparer(List<SortCriterion> criteria) : IComparer<Book>
    {
        private readonly List<SortCriterion> _criteria = criteria;

        public int Compare(Book? x, Book? y)
        {
            foreach (var criterion in _criteria)
            {
                var property = Selectors[criterion.Property];
                var comparison = Comparer<IComparable>.Default.Compare(property(x!), property(y!));

                if (comparison == 0)
                    continue;

                return criterion.Direction == (SortDirection.Descending) 
                    ? -comparison 
                    : comparison;
            }

            return 0;
        }
    }
}
