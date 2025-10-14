using Library.Application.DTOs.Books;
using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Core.Enums;
using Library.Infrastructure.Repositories;

public class BookService : IBookService
{
    private readonly IBookRepository _repo;
    private readonly IUnitOfWork _unit;

    public BookService(IBookRepository repo, IUnitOfWork unit)
    {
        _repo = repo;
        _unit = unit;
    }

    public async Task<List<BookDto>> GetAllAsync()
    {
        var books = await _repo.GetAllAsync();
        return books.Select(MapToDto).ToList();
    }

    public async Task<BookDetailsDto?> GetByIdAsync(Guid id)
    {
        var book = await _repo.GetByIdAsync(id);
        if (book == null) return null;

        var dto = MapToDetailsDto(book);
        return dto;
    }

    public async Task<Guid> CreateAsync(CreateBookDto dto)
    {
        var book = new Book
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            ISBN = dto.ISBN,
            Edition = dto.Edition,
            PublicationYear = dto.PublicationYear,
            Summary = dto.Summary,
            PublisherId = dto.PublisherId,
            LanguageId = dto.LanguageId
        };

        // Parse status safely (avoid exception)
        if (!Enum.TryParse(dto.Status, true, out BookStatus status))
            status = BookStatus.Available;

        book.Status = status;

        // Add authors & categories (if exist)
        if (dto.AuthorIds != null)
            book.BookAuthors = dto.AuthorIds.Select(aid => new BookAuthor { AuthorId = aid }).ToList();

        if (dto.CategoryIds != null)
            book.BookCategories = dto.CategoryIds.Select(cid => new BookCategory { CategoryId = cid }).ToList();

        await _repo.AddAsync(book);
        await _unit.SaveChangesAsync();

        return book.Id;
    }


    public async Task<bool> UpdateAsync(UpdateBookDto dto)
    {
        var book = await _repo.GetByIdAsync(dto.Id);
        if (book == null) return false;

        book.Title = dto.Title;
        book.ISBN = dto.ISBN;
        book.Edition = dto.Edition;
        book.PublicationYear = dto.PublicationYear;
        book.Summary = dto.Summary;
        book.Status = Enum.Parse<BookStatus>(dto.Status ?? "Available");
        book.PublisherId = dto.PublisherId;
        book.LanguageId = dto.LanguageId;

        book.BookAuthors = dto.AuthorIds?.Select(id => new BookAuthor { AuthorId = id, BookId = book.Id }).ToList() ?? [];
        book.BookCategories = dto.CategoryIds?.Select(id => new BookCategory { CategoryId = id, BookId = book.Id }).ToList() ?? [];

        await _repo.UpdateAsync(book);
        await _unit.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var book = await _repo.GetByIdAsync(id);
        if (book == null) return false;

        await _repo.DeleteAsync(book);
        await _unit.SaveChangesAsync();
        return true;
    }

    public async Task<List<BookDto>> SearchAsync(string? title, string? author, string? category)
    {
        var books = await _repo.SearchAsync(title, author, category);
        return books.Select(MapToDto).ToList();
    }

    public async Task<List<BookDto>> GetByStatusAsync(string status)
    {
        if (!Enum.TryParse<BookStatus>(status, out var parsedStatus))
            return [];

        var books = await _repo.GetByStatusAsync(parsedStatus);
        return books.Select(MapToDto).ToList();
    }

    private BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            ISBN = book.ISBN ?? "",
            Edition = book.Edition ?? "",
            PublicationYear = book.PublicationYear,
            Summary = book.Summary,
            Status = book.Status.ToString(),
            PublisherName = book.Publisher?.Name,
            Language = book.Language?.Name,
            Authors = book.BookAuthors.Select(ba => ba.Author.FirstName).ToList(),
            Categories = book.BookCategories.Select(bc => bc.Category.Name).ToList()
        };
    }

    private BookDetailsDto MapToDetailsDto(Book book)
    {
        var dto = MapToDto(book);
        return new BookDetailsDto
        {
            Id = dto.Id,
            Title = dto.Title,
            ISBN = dto.ISBN,
            Edition = dto.Edition,
            PublicationYear = dto.PublicationYear,
            Summary = dto.Summary,
            Status = dto.Status,
            PublisherName = dto.PublisherName,
            Language = dto.Language,
            Authors = dto.Authors,
            Categories = dto.Categories,
            CoverUrls = book.Covers.Select(c => c.Url).ToList(),
            CopyCodes = book.Copies.Select(c => c.InventoryCode).ToList()
        };
    }
}
