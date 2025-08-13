using System.ComponentModel.DataAnnotations;

namespace ASP.Docentes.Models
{
    public class Aula
    {
        public int ID { get; set; }
        public String NumeroAula { get; set; }  // Ej: "Aula 101"
        public int Piso { get; set; }
        public int Capacidad { get; set; }

        public String Tipo { get; set; }

        // Disponibilidad se puede modelar aparte, pero aquí un ejemplo básico
        public List<Docente> Docentes { get; set; } = new List<Docente>();
    }
}
