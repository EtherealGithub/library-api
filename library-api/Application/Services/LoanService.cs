using AutoMapper;
using library_api.Application.DTOs.Loan;
using library_api.Application.Interfaces;
using library_api.Domain.Ports.OutputPorts;

namespace library_api.Application.Services
{
    public class LoanService : ILoanService
    {
        // Inyección de dependencias
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // Constructor
        public LoanService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Implementación

        Task<ReadLoanDto> ILoanService.CreateAsync(CreateLoanDto dto)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<ReadLoanDto>> ILoanService.GetActiveLoansAsync()
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<ReadLoanDto>> ILoanService.GetAllAsync()
        {
            throw new NotImplementedException();
        }

        Task<ReadLoanDto?> ILoanService.GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        Task<IEnumerable<ReadLoanDto>> ILoanService.GetLoansByStudentAsync(string studentName)
        {
            throw new NotImplementedException();
        }

        Task<ReadLoanDto> ILoanService.ReturnLoanAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
