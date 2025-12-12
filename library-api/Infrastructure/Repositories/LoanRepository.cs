using library_api.Domain.Entities;
using library_api.Domain.Ports.OutputPorts;
using library_api.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace library_api.Infrastructure.Repositories
{
    public class LoanRepository : Repository<LoanEntity>, ILoanRepository
    {
        public LoanRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<LoanEntity>> GetActiveLoansAsync()
        {
            return await _dbSet
                .Include(l => l.Book)
                .Where(l => l.Status == "Active")
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanEntity>> GetLoansByBookIdAsync(int bookId)
        {
            return await _dbSet
                .Include(l => l.Book)
                .Where(l => l.BookId == bookId)
                .ToListAsync();
        }

        public async Task<IEnumerable<LoanEntity>> GetLoansByStudentNameAsync(string studentName)
        {
            return await _dbSet
                .Include(l => l.Book)
                .Where(l => l.StudentName.Contains(studentName))
                .ToListAsync();
        }

        public async Task<LoanEntity?> GetLoanWithBookAsync(int id)
        {
            return await _dbSet
                .Include(l => l.Book)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public async Task<IEnumerable<LoanEntity>> GetAllWithBooksAsync()
        {
            return await _dbSet
                .Include(l => l.Book)
                .OrderByDescending(l => l.LoanDate)
                .ToListAsync();
        }
    }
}
