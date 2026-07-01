using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCursos.Domain.Entities
{
    public class Curso
    {
        public int IdCurso { get; set; }

        public string NombreCurso { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;

        public int DuracionHoras { get; set; }

        public int IdCategoria { get; set; }

        public int IdInstructor {  get; set; }

        public string NombreCategoria { get; set; } = string.Empty;

        public string NombreInstructor { get; set; } = string.Empty;
    }
}
