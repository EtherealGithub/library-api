using library_api.Domain.Entities;

namespace library_api.Domain.Ports.OutputPorts
{
    public interface ILoanRepository : IRepository<LoanEntity>
    {
        Task<IEnumerable<LoanEntity>> GetLoansByBookIdAsync(int bookId); 

    }
}
