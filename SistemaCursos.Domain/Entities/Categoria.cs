using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaCursos.Domain.Entities
{
    public class Categoria
    {
        public int idCategoria { get; set; } 

        public string NombreCategoria { get; set; } = string.Empty;

        public string Descripcion { get; set; } = string.Empty;
    }
}
