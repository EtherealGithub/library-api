using library_api.Domain.Entities;
using library_api.Domain.Ports.OutputPorts;
using library_api.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace library_api.Infrastructure.Repositories
{
    public class BookRepository : Repository<BookEntity>, IBookRepository
    {
        public BookRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<BookEntity?> GetByISBNAsync(string isbn)
        {
            return await _dbSet.FirstOrDefaultAsync(b => b.ISBN == isbn);
        }

        public async Task<bool> ISBNExistsAsync(string isbn)
        {
            return await _dbSet.AnyAsync(b => b.ISBN == isbn);
        }

        public async Task<IEnumerable<BookEntity>> GetBooksWithStockAsync()
        {
            return await _dbSet.Where(b => b.Stock > 0).ToListAsync();
        }

        public async Task<IEnumerable<BookEntity>> SearchByTitleOrAuthorAsync(string searchTerm)
        {
            return await _dbSet
                .Where(b => b.Title.Contains(searchTerm) || b.Author.Contains(searchTerm))
                .ToListAsync();
        }
    }
}
