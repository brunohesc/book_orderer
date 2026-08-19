# Documentação da Solução - Serviço de Ordenação de Livros

## 1. Visão Geral

A solução implementa um serviço de ordenação de livros (`BooksOrderer`) configurável por critérios de classificação (atributo e direção) lidos de um arquivo JSON (`appsettings.json`). A aplicação console (`BooksOrdering.Console`) carrega os dados dos livros a partir de `books.json`, invoca o serviço e apresenta o resultado.

A estrutura do repositório é:

```text
fgv-test/
├── BooksOrdering/           # Domínio e serviço de ordenação
│   ├── Book.cs
│   ├── BooksOrderer.cs
│   ├── IBooksOrderer.cs
│   ├── OrdenacaoException.cs
│   ├── SortCriterion.cs
│   └── SortDirection.cs
├── BooksOrdering.Console/   # Aplicação console
│   ├── Program.cs
│   ├── appsettings.json
│   └── books.json
├── BooksOrdering.Tests/     # Testes xUnit
│   └── BooksOrdererTests.cs
├── BooksOrdering.sln
├── DiagramaClasses.png      # Diagrama UML de classes
└── README.md                # Este documento
```

## 2. Diagrama de Classes UML

![Diagrama de Classes](DiagramaClasses.png)

## 3. Descrição das Classes

- **`Book`**: entidade de domínio com os atributos `Title`, `AuthorName` e `EditionYear`.
- **`SortCriterion`**: representa um critério de ordenação, composto por `Property` (nome do atributo) e `Direction` (`SortDirection`).
- **`SortDirection`**: enumeração com os valores `Ascending` e `Descending`.
- **`IBooksOrderer`**: contrato do serviço de ordenação.
- **`BooksOrderer`**: implementa `IBooksOrderer`. Recebe uma lista de `SortCriterion`, valida os critérios e ordena o conjunto de `Book`.
- **`OrdenacaoException`**: exceção de domínio usada para sinalizar erros de ordenação, configuração ou entradas inválidas.
- **`Program`**: ponto de entrada da aplicação console. Responsável por ler `appsettings.json` e `books.json`, tratar erros e exibir o resultado.

## 4. Decisões de Projeto

- **Configuração via arquivo JSON**: `appsettings.json` define os critérios de ordenação, permitindo alterar atributos e direções sem recompilar a aplicação.
- **Separação do domínio da aplicação**: o serviço `BooksOrderer` reside no projeto `BooksOrdering` e não depende de console, configuração ou I/O, facilitando testes.
- **Validações centralizadas**: propriedades e direções inválidas são detectadas na carga da configuração e no construtor do serviço, gerando `OrdenacaoException` com mensagens orientadoras.
- **Ordenação multi-critério**: `BookMultiComparer` aplica os critérios em ordem, retornando o primeiro resultado não nulo. A implementação usa `List<T>.Sort` com `IComparer<Book>`.
- **Tratamento de entradas inválidas**: arquivos ausentes, JSON inválido, conjunto vazio/nulo e livros nulos são tratados com `OrdenacaoException`.
- **Testes unitários**: projeto `BooksOrdering.Tests` cobre ordenação, validação de critérios, propriedades inválidas e casos de borda (conjunto vazio, nulo, livro nulo).

## 5. Instruções de Execução

```bash
# Construir e testar a solução
dotnet test BooksOrdering.sln

# Executar a aplicação console (appsettings.json e books.json no diretório atual)
cd BooksOrdering.Console
dotnet run
```

O arquivo `appsettings.json` deve conter a seção `Sorting` com os critérios. Exemplo:

```json
{
  "Sorting": [
    { "Property": "title", "Direction": "Ascending" },
    { "Property": "authorName", "Direction": "Ascending" }
  ]
}
```

O arquivo `books.json` deve conter a lista de livros a serem ordenados. Exemplo:

```json
[
  {
    "title": "Java How to Program",
    "authorName": "Deitel & Deitel",
    "editionYear": 2007
  },
  {
    "title": "Patterns of Enterprise Application Architecture",
    "authorName": "Martin Fowler",
    "editionYear": 2002
  },
  {
    "title": "Head First Design Patterns",
    "authorName": "Elisabeth Freeman",
    "editionYear": 2004
  },
  {
    "title": "Internet & World Wide Web: How to Program",
    "authorName": "Deitel & Deitel",
    "editionYear": 2007
  }
]
```

## 6. Resultado dos Testes

Última execução: `dotnet test BooksOrdering.sln`

```text
total: 22; falhou: 0; bem-sucedido: 22
```

Os casos de uso (título ascendente, autor ascendente, edição descendente combinada, nulo e conjunto vazio) e as validações estão cobertos.
