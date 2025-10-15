using System;
using AutoMapper;
using LibrarySystem.Business.DTOs;
using LibrarySystem.Data.Models;

namespace LibrarySystem.Business.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Book mappings
            CreateMap<Book, BookDto>();
            CreateMap<BookDto, Book>()
                .ForMember(dest => dest.BookId, opt => opt.Ignore())
                .ForMember(dest => dest.AvailableCopies, opt => opt.MapFrom(src => src.TotalCopies)); // Default available copies to total copies

            // User mappings
            CreateMap<User, UserDto>();
            CreateMap<UserDto, User>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.RegistrationDate, opt => opt.Ignore());

            // Borrowing mappings
            CreateMap<Borrowing, BorrowingDto>();
            CreateMap<BorrowingDto, Borrowing>()
                .ForMember(dest => dest.BorrowingId, opt => opt.Ignore())
                .ForMember(dest => dest.Book, opt => opt.Ignore())
                .ForMember(dest => dest.User, opt => opt.Ignore());
        }
    }
}