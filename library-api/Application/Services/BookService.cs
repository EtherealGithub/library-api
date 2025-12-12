using AutoMapper;
using library_api.Application.DTOs.Book;
using library_api.Application.Interfaces;
using library_api.Domain.Entities;
using library_api.Domain.Exceptions;
using library_api.Domain.Ports.OutputPorts;

namespace library_api.Application.Services
{
    public class BookService : IBookService
    {
        // Inyección de dependencias
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // Constructor
        public BookService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        //Implementación de los métodos de la interfaz IBookService
        public async Task<ReadBookDto> CreateAsync(CreateBookDto dto)
        {
            // Validar que el ISBN sea único
            var existingBook = await _unitOfWork.BookRepository.ISBNExistsAsync(dto.ISBN);
            if (existingBook)
            {
                throw new DuplicateEntityException("Book", "ISBN", dto.ISBN);
            }

            var book = _mapper.Map<BookEntity>(dto);
            var createdBook = await _unitOfWork.BookRepository.CreateAsync(book);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ReadBookDto>(createdBook);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _unitOfWork.BookRepository.GetByIdAsync(id);
            if (book == null)
            {
                throw new NotFoundException("Book", id);
            }

            // Verificar si hay préstamos activos
            var activeLoans = await _unitOfWork.LoanRepository.GetLoansByBookIdAsync(id);
            var hasActiveLoans = activeLoans.Any(l => l.Status == "Active");

            if (hasActiveLoans)
            {
                throw new BusinessRuleException(
                    "BookHasActiveLoans",
                    $"No se puede eliminar el libro con ID {id} porque tiene préstamos activos.");
            }

            var result = await _unitOfWork.BookRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            return result;
        }

        public async Task<IEnumerable<ReadBookDto>> GetAllAsync()
        {
            var books = await _unitOfWork.BookRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ReadBookDto>>(books);
        }

        public async Task<IEnumerable<ReadBookDto>> GetBooksWithStockAsync()
        {
            var books = await _unitOfWork.BookRepository.GetBooksWithStockAsync();
            return _mapper.Map<IEnumerable<ReadBookDto>>(books);
        }

        public async Task<ReadBookDto?> GetByIdAsync(int id)
        {
            var book = await _unitOfWork.BookRepository.GetByIdAsync(id);
            return book == null ? null : _mapper.Map<ReadBookDto>(book);
        }

        public async Task<IEnumerable<ReadBookDto>> SearchAsync(string searchTerm)
        {
            var books = await _unitOfWork.BookRepository.SearchByTitleOrAuthorAsync(searchTerm);
            return _mapper.Map<IEnumerable<ReadBookDto>>(books);
        }

        public async Task<ReadBookDto> UpdateAsync(int id, UpdateBookDto dto)
        {
            var book = await _unitOfWork.BookRepository.GetByIdAsync(id);
            if (book == null)
            {
                throw new NotFoundException("Book", id);
            }

            // Validar que el ISBN sea único en caso camie
            if (book.ISBN != dto.ISBN)
            {
                var existingBook = await _unitOfWork.BookRepository.ISBNExistsAsync(dto.ISBN);
                if (existingBook)
                {
                    throw new DuplicateEntityException("Book", "ISBN", dto.ISBN);
                }
            }

            _mapper.Map(dto, book);
            var updatedBook = await _unitOfWork.BookRepository.UpdateAsync(book);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ReadBookDto>(updatedBook);
        }
    }
}
