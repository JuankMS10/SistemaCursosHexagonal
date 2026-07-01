using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCursos.Domain.Entities
{
    public class Instructor
    {
        public int IdIntructor { get; set; }

        public string NombreInstructor { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;
    }
}
