using AutoMapper;
using FluentValidation;
using Library.Application.DTOs.Books;
using Library.Application.Interfaces;
using Library.Core.Entities;
using Library.Infrastructure.Persistence;


namespace Library.Infrastructure.Services
{
    public class BookService : IBookService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateBookDto> _createValidator;
        private readonly IValidator<UpdateBookDto> _updateValidator;
        private readonly IActivityLogger _logger;
        LibraryDbContext _context;

        public BookService(
             IUnitOfWork unitOfWork,
             IMapper mapper,
             IValidator<CreateBookDto> createValidator,
             IValidator<UpdateBookDto> updateValidator,
             IActivityLogger logger,
             LibraryDbContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _createValidator = createValidator;
            _updateValidator = updateValidator;
            _logger = logger;
            _context = context;
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            var books = await _unitOfWork.Books.GetAllAsync();
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<BookDetailsDto?> GetByIdAsync(Guid id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null) return null;

            var fullBook = await _unitOfWork.Books.FindAsync(b => b.Id == id);
            var loaded = fullBook.FirstOrDefault();

            if (loaded == null) return null;

            await _context.Entry(loaded).Collection(b => b.BookAuthors).LoadAsync();
            await _context.Entry(loaded).Collection(b => b.BookCategories).LoadAsync();
            await _context.Entry(loaded).Reference(b => b.Publisher).LoadAsync();
            await _context.Entry(loaded).Reference(b => b.Language).LoadAsync();
            await _context.Entry(loaded).Collection(b => b.Covers).LoadAsync();
            await _context.Entry(loaded).Collection(b => b.Copies).LoadAsync();

            return _mapper.Map<BookDetailsDto>(loaded);
        }

        public async Task<BookDetailsDto?> CreateAsync(CreateBookDto dto)
        {
            var validation = await _createValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var book = _mapper.Map<Book>(dto);
            await _unitOfWork.Books.AddAsync(book);
            await _unitOfWork.SaveChangesAsync();

            if (dto.AuthorIds != null)
            {
                foreach (var authorId in dto.AuthorIds)
                {
                    _context.BookAuthors.Add(new BookAuthor
                    {
                        BookId = book.Id,
                        AuthorId = authorId
                    });
                }
            }

            if (dto.CategoryIds != null)
            {
                foreach (var catId in dto.CategoryIds)
                {
                    _context.BookCategories.Add(new BookCategory
                    {
                        BookId = book.Id,
                        CategoryId = catId
                    });
                }
            }

            await _unitOfWork.SaveChangesAsync();

            await _logger.LogAsync("system", "Create Book", nameof(Book), $"Book '{book.Title}' created");

            return await GetByIdAsync(book.Id);
        }

        public async Task<bool> UpdateAsync(UpdateBookDto dto)
        {
            var validation = await _updateValidator.ValidateAsync(dto);
            if (!validation.IsValid)
                throw new ValidationException(validation.Errors);

            var book = await _unitOfWork.Books.GetByIdAsync(dto.Id);
            if (book == null) return false;

            await _context.Entry(book).Collection(b => b.BookAuthors).LoadAsync();
            await _context.Entry(book).Collection(b => b.BookCategories).LoadAsync();

            _mapper.Map(dto, book);
            book.BookAuthors.Clear();
            book.BookCategories.Clear();

            if (dto.AuthorIds != null)
                book.BookAuthors = dto.AuthorIds.Select(id => new BookAuthor { AuthorId = id, BookId = book.Id }).ToList();

            if (dto.CategoryIds != null)
                book.BookCategories = dto.CategoryIds.Select(id => new BookCategory { CategoryId = id, BookId = book.Id }).ToList();

            await _unitOfWork.SaveChangesAsync();

            await _logger.LogAsync("system", "Update Book", nameof(Book), $"Book '{book.Title}' updated");

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var book = await _unitOfWork.Books.GetByIdAsync(id);
            if (book == null) return false;

            _unitOfWork.Books.Remove(book);
            await _unitOfWork.SaveChangesAsync();

            await _logger.LogAsync("system", "Delete Book", nameof(Book), $"Book '{book.Title}' deleted");

            return true;
        }

        public async Task<IEnumerable<BookDto>> SearchAsync(string? title, string? author, string? category)
        {
            var books = await _unitOfWork.Books.SearchAsync(title, author, category);
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }

        public async Task<IEnumerable<BookDto>> GetByStatusAsync(string status)
        {
            var books = await _unitOfWork.Books.GetByStatusAsync(status);
            return _mapper.Map<IEnumerable<BookDto>>(books);
        }
    }
}
