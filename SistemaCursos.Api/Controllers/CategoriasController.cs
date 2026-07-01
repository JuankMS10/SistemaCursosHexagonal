using Microsoft.AspNetCore.Mvc;
using SistemaCursos.Application.Interfaces;
using SistemaCursos.Domain.Entities;

namespace SistemaCursos.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriasController(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        [HttpGet]
        public async Task<IActionResult> MostrarCategorias()
        {
            var categorias = await _categoriaRepository.MostrarCategorias();
            return Ok(categorias);
        }

        [HttpPost]
        public async Task<IActionResult> CrearCategoria([FromBody] Categoria categoria)
        {
            await _categoriaRepository.CrearCategoria(categoria);
            return Ok(new { mensaje = "Categoría creada correctamente" });
        }

        [HttpDelete("{idCategoria}")]
        public async Task<IActionResult> EliminarCategoria(int idCategoria)
        {
            await _categoriaRepository.EliminarCategoria(idCategoria);
            return Ok(new { mensaje = "Categoría eliminada correctamente" });
        }
    }
}
