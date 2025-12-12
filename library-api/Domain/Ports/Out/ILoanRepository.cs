using library_api.Domain.Entities;

namespace library_api.Domain.Ports.Out
{
    public interface ILoanRepository : IRepository<LoanEntity>
    {
        Task<IEnumerable<LoanEntity>> GetLoansByBookIdAsync(int bookId); 

    }
}
