using System;
using System.Collections.Generic;
using System.Linq;
using br.fgv;
using Xunit;

namespace BooksOrdering.Tests;

public class BooksOrdererTests
{
    private static readonly List<Book> TestBooks = new()
    {
        new() { Title = "Java How to Program", AuthorName = "Deitel & Deitel", EditionYear = 2007 },
        new() { Title = "Patterns of Enterprise Application Architecture", AuthorName = "Martin Fowler", EditionYear = 2002 },
        new() { Title = "Head First Design Patterns", AuthorName = "Elisabeth Freeman", EditionYear = 2004 },
        new() { Title = "Internet & World Wide Web: How to Program", AuthorName = "Deitel & Deitel", EditionYear = 2007 }
    };

    [Fact]
    public void Ordenar_PorTituloAscendente_AutorAscendente_Retorna_3_4_1_2()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "title", Direction = SortDirection.Ascending },
            new() { Property = "authorName", Direction = SortDirection.Ascending }
        });

        var result = orderer.Order(TestBooks);

        Assert.Equal(new List<int> { 3, 4, 1, 2 }, ToIds(result));
    }

    [Fact]
    public void Ordenar_PorAutorAscendente_TituloDescendente_Retorna_1_4_3_2()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "authorName", Direction = SortDirection.Ascending },
            new() { Property = "title", Direction = SortDirection.Descending }
        });

        var result = orderer.Order(TestBooks);

        Assert.Equal(new List<int> { 1, 4, 3, 2 }, ToIds(result));
    }

    [Fact]
    public void Ordenar_PorEdicaoDescendente_AutorDescendente_TituloAscendente_Retorna_4_1_3_2()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "editionYear", Direction = SortDirection.Descending },
            new() { Property = "authorName", Direction = SortDirection.Descending },
            new() { Property = "title", Direction = SortDirection.Ascending }
        });

        var result = orderer.Order(TestBooks);

        Assert.Equal(new List<int> { 4, 1, 3, 2 }, ToIds(result));
    }

    [Fact]
    public void Ordenar_ConjuntoVazio_Lanca_OrdenacaoException()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "title", Direction = SortDirection.Ascending }
        });

        Assert.Throws<OrdenacaoException>(() => orderer.Order(new List<Book>()));
    }

    [Fact]
    public void Ordenar_ConjuntoNulo_Lanca_OrdenacaoException()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "title", Direction = SortDirection.Ascending }
        });

        Assert.Throws<OrdenacaoException>(() => orderer.Order(null!));
    }

    [Fact]
    public void Criar_ComCriteriosNulos_Lanca_OrdenacaoException()
    {
        var ex = Assert.Throws<OrdenacaoException>(() => new BooksOrderer(null!));
        Assert.Equal("Os critérios de ordenação não podem ser nulos.", ex.Message);
    }

    [Fact]
    public void Criar_ComPropriedadeVazia_Lanca_OrdenacaoException()
    {
        var ex = Assert.Throws<OrdenacaoException>(() => new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "", Direction = SortDirection.Ascending }
        }));
        Assert.Equal("A propriedade de ordenação não pode ser vazia.", ex.Message);
    }

    [Fact]
    public void Criar_ComPropriedadeInvalida_Lanca_OrdenacaoException_ComMensagemInformativa()
    {
        var ex = Assert.Throws<OrdenacaoException>(() => new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "Bolinha", Direction = SortDirection.Ascending }
        }));
        Assert.Contains("Propriedade de ordenação inválida", ex.Message);
        Assert.Contains("title", ex.Message);
        Assert.Contains("authorName", ex.Message);
        Assert.Contains("editionYear", ex.Message);
    }

    [Theory]
    [InlineData("title", true)]
    [InlineData("authorName", true)]
    [InlineData("editionYear", true)]
    [InlineData("TITLE", true)]
    [InlineData("AuthorName", true)]
    [InlineData("EdItIoNyEaR", true)]
    [InlineData("Bolinha", false)]
    [InlineData("ano", false)]
    [InlineData("", false)]
    public void IsValidProperty_IndicaSePropriedadeESuportada(string property, bool expected)
    {
        Assert.Equal(expected, BooksOrderer.IsValidProperty(property));
    }

    [Fact]
    public void Ordenar_ComApenasUmLivro_RetornaOLivro()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "title", Direction = SortDirection.Ascending }
        });

        var result = orderer.Order(new List<Book> { TestBooks[0] });

        var single = Assert.Single(result);
        Assert.Equal(TestBooks[0].Title, single.Title);
    }

    [Fact]
    public void Ordenar_ComLivroNuloNoConjunto_Lanca_OrdenacaoException()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "title", Direction = SortDirection.Ascending }
        });

        Assert.Throws<OrdenacaoException>(() => orderer.Order(new List<Book> { TestBooks[0], null! }));
    }

    [Fact]
    public void Ordenar_PorAnoEdicaoAscendente_TituloAscendente_Retorna_2_3_4_1()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "editionYear", Direction = SortDirection.Ascending },
            new() { Property = "title", Direction = SortDirection.Ascending }
        });

        var result = orderer.Order(TestBooks);

        Assert.Equal(new List<int> { 2, 3, 4, 1 }, ToIds(result));
    }

    [Fact]
    public void Ordenar_Somente_PorTituloAscendente_Retorna_3_4_1_2()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "title", Direction = SortDirection.Ascending }
        });

        var result = orderer.Order(TestBooks);

        Assert.Equal(new List<int> { 3, 4, 1, 2 }, ToIds(result));
    }

    [Fact]
    public void Ordenar_Somente_PorAutorAscendente_Retorna_1_4_3_2()
    {
        var orderer = new BooksOrderer(new List<SortCriterion>
        {
            new() { Property = "authorName", Direction = SortDirection.Ascending }
        });

        var result = orderer.Order(TestBooks);

        Assert.Equal(new List<int> { 1, 4, 3, 2 }, ToIds(result));
    }

    private static List<int> ToIds(IEnumerable<Book> books)
    {
        return books.Select(b => TestBooks.IndexOf(b) + 1).ToList();
    }
}
