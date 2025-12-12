using System.ComponentModel.DataAnnotations;

namespace library_api.Application.DTOs.Book
{
    public class UpdateBookDto
    {
        [Required(ErrorMessage = "El título es un campo obligatorio")]
        [StringLength(200, ErrorMessage = "El título no puede exceder 200 caracteres")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "El autor es un campo obligatorio")]
        [StringLength(150, ErrorMessage = "El autor no puede exceder 150 caracteres")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "El ISBN es un campo obligatorio")]
        [StringLength(20, ErrorMessage = "El ISBN no puede exceder 20 caracteres")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "El stock es un campo obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock debe ser un número entero positivo")]
        public int Stock { get; set; }
    }
}
