using System.ComponentModel.DataAnnotations;

namespace waPWS2026Blazor.Components.Pages
{
    public class Comentario
    {
        [Key]
        public int idComentario { get; set; }
        [Required(ErrorMessage = "El nombre no puede estar vacio")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage = "El email no puede estar vacio")]
        [EmailAddress(ErrorMessage = "Formato de email invalido")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "El tipo de comentario no puede estar vacio")]
        public string? TipoComentario { get; set; }
        [Required(ErrorMessage = "El comentario no puede estar vacio")]
        public string? Comentarios { get; set; }
    }
}
