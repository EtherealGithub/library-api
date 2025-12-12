using library_api.Application.DTOs.Loan;

namespace library_api.Application.Interfaces
{
    public interface ILoanService
    {
        Task<ReadLoanDto?> GetByIdAsync(int id);
        Task<IEnumerable<ReadLoanDto>> GetAllAsync();
        Task<IEnumerable<ReadLoanDto>> GetActiveLoansAsync();
        Task<ReadLoanDto> CreateAsync(CreateLoanDto dto);
        Task<ReadLoanDto> ReturnLoanAsync(int id);
        Task<IEnumerable<ReadLoanDto>> GetLoansByStudentAsync(string studentName);
    }
}
