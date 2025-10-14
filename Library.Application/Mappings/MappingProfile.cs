using AutoMapper;
using Library.Application.DTOs.Books;
using Library.Core.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Library.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookDto>()
                .ForMember(dest => dest.Authors, opt => opt.MapFrom(src =>
                    src.BookAuthors.Select(a => $"{a.Author.FirstName} {a.Author.LastName}").ToList()))
                .ForMember(dest => dest.Categories, opt => opt.MapFrom(src =>
                    src.BookCategories.Select(c => c.Category.Name).ToList()))
                .ForMember(dest => dest.PublisherName, opt => opt.MapFrom(src => src.Publisher != null ? src.Publisher.Name : null))
                .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language != null ? src.Language.Name : null));

            CreateMap<Book, BookDetailsDto>()
                .IncludeBase<Book, BookDto>()
                .ForMember(dest => dest.CoverUrls, opt => opt.MapFrom(src => src.Covers.Select(c => c.Url)))
                .ForMember(dest => dest.CopyCodes, opt => opt.MapFrom(src => src.Copies.Select(c => c.InventoryCode)));

            CreateMap<CreateBookDto, Book>();
            CreateMap<UpdateBookDto, Book>();

            CreateMap<BookDto, Book>()
                .ForMember(dest => dest.BookAuthors, opt => opt.MapFrom(src =>src.Authors
                    ))
                .ForMember(dest => dest.BookCategories, opt => opt.MapFrom(src =>
                    src.Categories))
                .ForMember(dest => dest.Publisher, opt => opt.MapFrom(src => src.PublisherName))
                .ForMember(dest => dest.Language, opt => opt.MapFrom(src => src.Language));
        }
    }
}
