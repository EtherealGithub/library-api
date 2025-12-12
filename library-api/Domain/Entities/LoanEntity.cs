namespace library_api.Domain.Entities
{
    public class LoanEntity
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public DateTime LoanDate { get; set; } = DateTime.Now;
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "Active"; // ( Active, Returned )
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Prpiedades de navegacion
        public BookEntity? Book { get; set; }

        // Metodos auxiliares
        public bool IsActive()
        {
            return Status == "Active";
        }

        public void Return()
        {
            Status = "Returned";
            ReturnDate = DateTime.Now;
        }

    }
}
