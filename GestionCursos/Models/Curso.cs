
namespace GestionCursos.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Docente { get; set; } = "";
        public bool Activo { get; set; }
    }
}
