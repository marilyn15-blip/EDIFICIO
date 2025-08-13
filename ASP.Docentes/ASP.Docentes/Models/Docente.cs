using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.Docentes.Models
{
    public class Docente
    {
        [Key]
        public int ID { get; set; }
      
        public string Nombre { get; set; }

       
        [EmailAddress]
        public string Correo { get; set; }

      
        public string Facultad { get; set; }

        public int? AulaId { get; set; }

        public Aula? Aula { get; set; }

    }
}
