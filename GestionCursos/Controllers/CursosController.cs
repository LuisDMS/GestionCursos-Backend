using Microsoft.AspNetCore.Mvc;
using GestionCursos.Models;
using GestionCursos.Services;

namespace GestionCursos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly CursoService _service;

        public CursosController(CursoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult ObtenerTodos()
        {
            return Ok(_service.ObtenerTodos());
        }

        [HttpGet("{id}")]
        public IActionResult ObtenerPorId(int id)
        {
            var curso = _service.ObtenerPorId(id);

            if (curso == null)
                return NotFound();

            return Ok(curso);
        }

        [HttpPost]
        public IActionResult Agregar(Curso curso)
        {
            var nuevoCurso = _service.Agregar(curso);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = nuevoCurso.Id },
                nuevoCurso
            );
        }

        [HttpPut("{id}")]
        public IActionResult Actualizar(int id, Curso curso)
        {
            var resultado = _service.Actualizar(id, curso);

            if (!resultado)
                return NotFound();

            return Ok("Curso actualizado correctamente");
        }

        [HttpDelete("{id}")]
        public IActionResult Eliminar(int id)
        {
            var resultado = _service.Eliminar(id);

            if (!resultado)
                return NotFound();

            return Ok("Curso eliminado correctamente");
        }
    }
}
