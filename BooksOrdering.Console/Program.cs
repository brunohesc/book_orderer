using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using br.fgv;
using Microsoft.Extensions.Configuration;

namespace BooksOrdering.ConsoleApp;

/// <summary>
/// Aplicação console que executa o serviço de ordenação de livros.
/// </summary>
internal class Program
{
    private const string AppSettingsFileName = "appsettings.json";
    private const string BooksFileName = "books.json";
    private const string SortingSectionName = "Sorting";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Ponto de entrada da aplicação.
    /// </summary>
    private static int Main()
    {
        try
        {
            var criteria = LoadSortCriteria();
            var books = LoadBooks();
            var ordered = new BooksOrderer(criteria).Order(books);
            PrintResult(ordered);
            return PromptAndExit(0);
        }
        catch (OrdenacaoException ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
            return PromptAndExit(1);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
            return PromptAndExit(1);
        }
    }

    private static List<SortCriterion> LoadSortCriteria()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(AppSettingsFileName, optional: false, reloadOnChange: false)
            .Build();

        var criteria = new List<SortCriterion>();
        foreach (var item in configuration.GetSection(SortingSectionName).GetChildren())
        {
            var property = item.GetValue<string>("Property") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(property) || !BooksOrderer.IsValidProperty(property))
                throw new OrdenacaoException(
                    $"Propriedade de ordenação inválida: '{property}'. " +
                    "Valores válidos são 'title', 'authorName' e 'editionYear'.");

            var directionValue = item.GetValue<string>("Direction") ?? string.Empty;
            if (!Enum.TryParse<SortDirection>(directionValue, true, out var direction))
                throw new OrdenacaoException(
                    $"Direção de ordenação inválida: '{directionValue}'. " +
                    "Valores válidos são 'Ascending' e 'Descending'.");

            criteria.Add(new SortCriterion { Property = property, Direction = direction });
        }

        if (criteria.Count == 0)
            throw new OrdenacaoException(
                $"A configuração de ordenação não foi encontrada no arquivo '{AppSettingsFileName}'. " +
                "Adicione o arquivo na mesma pasta do executável com a seção 'Sorting'. " +
                "Exemplo: [ { \"Property\": \"title\", \"Direction\": \"Ascending\" } ].");

        return criteria;
    }

    private static List<Book> LoadBooks()
    {
        var booksPath = Path.Combine(Directory.GetCurrentDirectory(), BooksFileName);
        if (!File.Exists(booksPath))
            throw new OrdenacaoException(
                $"Arquivo '{BooksFileName}' não encontrado em '{Directory.GetCurrentDirectory()}'. " +
                $"Adicione o arquivo '{BooksFileName}' na pasta de trabalho atual. " +
                "O conteúdo deve ser um array JSON de objetos com as propriedades 'title', 'authorName' e 'editionYear'.");

        var json = File.ReadAllText(booksPath);

        if (string.IsNullOrWhiteSpace(json))
            throw new OrdenacaoException(
                $"O arquivo '{BooksFileName}' está vazio. " +
                "Preencha-o com um array JSON de objetos contendo as propriedades 'title', 'authorName' e 'editionYear'.");

        try
        {
            var books = JsonSerializer.Deserialize<List<Book>>(json, JsonOptions);
            if (books == null || books.Count == 0)
                throw new OrdenacaoException(
                    $"O arquivo '{BooksFileName}' está vazio ou não contém livros. " +
                    "Preencha-o com um array JSON de objetos contendo as propriedades 'title', 'authorName' e 'editionYear'.");

            return books;
        }
        catch (JsonException)
        {
            throw new OrdenacaoException(
                $"O arquivo '{BooksFileName}' não contém um JSON válido. " +
                "O conteúdo deve ser um array JSON de objetos com as propriedades 'title', 'authorName' e 'editionYear'.");
        }
    }

    private static void PrintResult(IEnumerable<Book> ordered)
    {
        Console.WriteLine("Ordem resultante:");
        foreach (var book in ordered)
        {
            Console.WriteLine($"- {book.Title} ({book.AuthorName}, {book.EditionYear})");
        }
    }

    private static int PromptAndExit(int exitCode)
    {
        Console.WriteLine();
        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey(intercept: true);
        return exitCode;
    }
}
