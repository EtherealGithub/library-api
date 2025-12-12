using AutoMapper;
using library_api.Application.DTOs.Book;
using library_api.Application.DTOs.Loan;
using library_api.Domain.Entities;

namespace library_api.Application.Mappings
{
    public class MappingProfile : Profile // AutoMapper
    {
        public MappingProfile() {

            ///Mapeos para Book
            //Mapeos de Salida
            CreateMap<BookEntity, ReadBookDto>()
                .ForMember(dest => dest.HasStock, opt => opt.MapFrom(src => src.HasStock()));

            //Mapeos de Entrada
            CreateMap<CreateBookDto, BookEntity>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<UpdateBookDto, BookEntity>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());


            /// Mapeos para Loan
            //Mapeos de Salida
            CreateMap<LoanEntity, ReadLoanDto>()
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Book != null ? src.Book.Title : string.Empty))
                .ForMember(dest => dest.BookISBN, opt => opt.MapFrom(src => src.Book != null ? src.Book.ISBN : string.Empty));

            //Mapeos de Entrada
            CreateMap<CreateLoanDto, LoanEntity>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.LoanDate, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Active"));
        }
    }
}
