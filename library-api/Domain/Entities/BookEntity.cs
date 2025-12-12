namespace library_api.Domain.Entities
{
    public class BookEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int Stock { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Propiedades de navegacion
        public ICollection<LoanEntity> Loans { get; set; } = new List<LoanEntity>();


        // Metodos auxiliares
        public bool HasStock()
        {
            return Stock > 0;
        }

        public void DecreaseStock()
        {
            if (Stock > 0)
                Stock = Stock - 1;
        }

        public void IncreaseStock()
        {
            Stock = Stock + 1;
        }
    }
}
