using library_api.Application.DTOs.Book;

namespace library_api.Application.Interfaces
{
    public interface IBookService
    {
        Task<ReadBookDto?> GetByIdAsync(int id);
        Task<IEnumerable<ReadBookDto>> GetAllAsync();
        Task<ReadBookDto> CreateAsync(CreateBookDto dto);
        Task<ReadBookDto> UpdateAsync(int id, UpdateBookDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ReadBookDto>> GetBooksWithStockAsync();
        Task<IEnumerable<ReadBookDto>> SearchAsync(string searchTerm);
    }
}
