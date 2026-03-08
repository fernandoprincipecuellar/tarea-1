using System.ComponentModel.DataAnnotations;

namespace tarea_1.Models
{
    public class GameJamRegistration
    {
        [Required]
        [Display(Name = "Nombre del Jugador")]
        public string PlayerName { get; set; }

        [Required]
        [Display(Name = "Fecha de Nacimiento")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }

        [Display(Name = "Hobbies")]
        public string Hobbies { get; set; }

        [Display(Name = "Pago de Matrícula")]
        public bool HasPaid { get; set; }
    }
}