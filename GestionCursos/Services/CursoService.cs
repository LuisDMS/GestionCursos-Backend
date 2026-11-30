
using GestionCursos.Models;

namespace GestionCursos.Services
{
    public class CursoService
    {
        private List<Curso> cursos = new List<Curso>
        {
            new Curso { Id = 1, Nombre = "Angular", Docente = "Carlos Pérez", Activo = true },
            new Curso { Id = 2, Nombre = "ASP.NET Core", Docente = "María López", Activo = true },
            new Curso { Id = 3, Nombre = "Base de Datos", Docente = "Juan Torres", Activo = false }
        };

        public List<Curso> ObtenerTodos()
        {
            return cursos;
        }

        public Curso? ObtenerPorId(int id)
        {
            return cursos.FirstOrDefault(c => c.Id == id);
        }

        public Curso Agregar(Curso curso)
        {
            curso.Id = cursos.Count == 0 ? 1 : cursos.Max(c => c.Id) + 1;
            cursos.Add(curso);
            return curso;
        }

        public bool Actualizar(int id, Curso curso)
        {
            var existente = ObtenerPorId(id);

            if (existente == null)
                return false;

            existente.Nombre = curso.Nombre;
            existente.Docente = curso.Docente;
            existente.Activo = curso.Activo;

            return true;
        }

        public bool Eliminar(int id)
        {
            var curso = ObtenerPorId(id);

            if (curso == null)
                return false;

            cursos.Remove(curso);
            return true;
        }
    }
}
