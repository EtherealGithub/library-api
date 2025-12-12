using AutoMapper;
using library_api.Application.DTOs.Loan;
using library_api.Application.Interfaces;
using library_api.Domain.Entities;
using library_api.Domain.Exceptions;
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

        public async Task<ReadLoanDto> CreateAsync(CreateLoanDto dto)
        {
            // Verificar que el libro exista
            var book = await _unitOfWork.BookRepository.GetByIdAsync(dto.BookId);
            if (book == null)
            {
                throw new NotFoundException("Book", dto.BookId);
            }

            // No se presta un libro sin stock
            if (!book.HasStock())
            {
                throw new BusinessRuleException(
                    "NoStockAvailable",
                    $"No se puede realizar el préstamo. El libro '{book.Title}' no tiene stock disponible.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Crear el préstamo
                var loan = _mapper.Map<LoanEntity>(dto);
                loan.LoanDate = DateTime.Now;
                loan.Status = "Active";

                var createdLoan = await _unitOfWork.LoanRepository.CreateAsync(loan);

                // Cuando se crea un préstamo, se debe decrementar el stock del libro
                book.DecreaseStock();
                await _unitOfWork.BookRepository.UpdateAsync(book);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                // Obtener el préstamo con la información del libro
                var loanWithBook = await _unitOfWork.LoanRepository.GetLoanWithBookAsync(createdLoan.Id);
                return _mapper.Map<ReadLoanDto>(loanWithBook!);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<IEnumerable<ReadLoanDto>> GetActiveLoansAsync()
        {
            var loans = await _unitOfWork.LoanRepository.GetActiveLoansAsync();
            return _mapper.Map<IEnumerable<ReadLoanDto>>(loans);
        }

        public async Task<IEnumerable<ReadLoanDto>> GetAllAsync()
        {
            var loans = await _unitOfWork.LoanRepository.GetAllWithBooksAsync();
            return _mapper.Map<IEnumerable<ReadLoanDto>>(loans);
        }

        public async Task<ReadLoanDto?> GetByIdAsync(int id)
        {
            var loan = await _unitOfWork.LoanRepository.GetLoanWithBookAsync(id);
            return loan == null ? null : _mapper.Map<ReadLoanDto>(loan);
        }

        public async Task<IEnumerable<ReadLoanDto>> GetLoansByStudentAsync(string studentName)
        {
            var loans = await _unitOfWork.LoanRepository.GetLoansByStudentNameAsync(studentName);
            return _mapper.Map<IEnumerable<ReadLoanDto>>(loans);
        }

        public async Task<ReadLoanDto> ReturnLoanAsync(int id)
        {
            var loan = await _unitOfWork.LoanRepository.GetLoanWithBookAsync(id);
            if (loan == null)
            {
                throw new NotFoundException("Loan", id);
            }

            if (!loan.IsActive())
            {
                throw new BusinessRuleException(
                    "LoanAlreadyReturned",
                    "Este préstamo ya fue devuelto anteriormente.");
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // Se marca el préstamo como devuelto
                loan.Return();
                await _unitOfWork.LoanRepository.UpdateAsync(loan);

                // Al devolver el libro, se incrementa su stock
                var book = await _unitOfWork.BookRepository.GetByIdAsync(loan.BookId);
                if (book != null)
                {
                    book.IncreaseStock();
                    await _unitOfWork.BookRepository.UpdateAsync(book);
                }

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return _mapper.Map<ReadLoanDto>(loan);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
