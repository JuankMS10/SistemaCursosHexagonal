using SistemaCursos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCursos.Application.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> MostrarCategorias();

        Task CrearCategoria(Categoria categoria);

        Task EliminarCategoria(int idCategoria);
    }
}
