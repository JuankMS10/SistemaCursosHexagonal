using Microsoft.AspNetCore.Mvc;
using SistemaCursos.Application.Interfaces;
using SistemaCursos.Domain.Entities;

namespace SistemaCursos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstructoresController : ControllerBase
    {
        private readonly IInstructorRepository _instructorRepository;

        public InstructoresController(IInstructorRepository instructorRepository)
        {
            _instructorRepository = instructorRepository;
        }

        [HttpGet]
        public async Task<IActionResult> MostrarInstructores()
        {
            var instructores = await _instructorRepository.MostrarInstructores();
            return Ok(instructores);
        }

        [HttpPost]
        public async Task<IActionResult> CrearInstructor([FromBody] Instructor instructor)
        {
            await _instructorRepository.CrearInstructor(instructor);
            return Ok(new { mensaje = "Instructor creado correctamente" });
        }

        [HttpDelete("{idInstructor}")]
        public async Task<IActionResult> EliminarInstructor(int idInstructor)
        {
            await _instructorRepository.EliminarInstructor(idInstructor);
            return Ok(new { mensaje = "Instructor eliminado correctamente" });
        }
    }
}
