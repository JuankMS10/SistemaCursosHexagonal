using SistemaCursos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCursos.Application.Interfaces
{
    public interface ICursoRepository
    {
        Task<IEnumerable<Curso>> MostrarCursos();

        Task CrearCurso(Curso curso);

        Task EliminarCurso(int idCurso);
    }
}
