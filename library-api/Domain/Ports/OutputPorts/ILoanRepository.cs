using library_api.Domain.Entities;

namespace library_api.Domain.Ports.OutputPorts
{
    public interface ILoanRepository : IRepository<LoanEntity>
    {
        Task<IEnumerable<LoanEntity>> GetLoansByBookIdAsync(int bookId);

        Task<LoanEntity?> GetLoanWithBookAsync(int loanId);

        Task<IEnumerable<LoanEntity>> GetAllWithBooksAsync();

        Task<IEnumerable<LoanEntity>> GetActiveLoansAsync();

        Task<IEnumerable<LoanEntity>> GetLoansByStudentNameAsync(string studentName);

    }
}
