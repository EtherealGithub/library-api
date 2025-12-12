using library_api.Domain.Entities;

namespace library_api.Domain.Ports.Out
{
    public interface IBookRepository : IRepository<BookEntity>
    {
        Task<bool> ISBNExistsAsync(string isbn);

        Task<IEnumerable<BookEntity>> GetBooksWithStockAsync();

        Task<IEnumerable<BookEntity>> SearchByTitleOrAuthorAsync(string titleOrAuthor);
    }
}
