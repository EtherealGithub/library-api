namespace library_api.Domain.Ports.Out
{
    public interface IUnitOfWork : IDisposable
    {
        IBookRepository BookRepository { get; }
        ILoanRepository LoanRepository { get; }
        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
