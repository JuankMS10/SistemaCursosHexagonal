using SistemaCursos.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCursos.Application.Interfaces
{
    public interface IInstructorRepository
    {
        Task<IEnumerable<Instructor>> MostrarInstructores();

        Task CrearInstructor(Instructor instructor);

        Task EliminarInstructor(int IdInstructor);
    }
}
