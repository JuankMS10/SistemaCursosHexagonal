using Microsoft.AspNetCore.Mvc;
using SistemaCursos.Application.Interfaces;
using SistemaCursos.Domain.Entities;

namespace SistemaCursos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        private readonly ICursoRepository _cursoRepository;

        public CursosController(ICursoRepository cursoRepository)
        {
            _cursoRepository = cursoRepository;
        }

        [HttpGet]
        public async Task<IActionResult> MostrarCursos()
        {
            var cursos = await _cursoRepository.MostrarCursos();
            return Ok(cursos);
        }

        [HttpPost]
        public async Task<IActionResult> CrearCurso([FromBody] Curso curso)
        {
            await _cursoRepository.CrearCurso(curso);
            return Ok(new { mensaje = "Curso creado correctamente" });
        }

        [HttpDelete("{idCurso}")]
        public async Task<IActionResult> EliminarCurso(int idCurso)
        {
            await _cursoRepository.EliminarCurso(idCurso);
            return Ok(new { mensaje = "Curso eliminado correctamente" });
        }
    }
}
