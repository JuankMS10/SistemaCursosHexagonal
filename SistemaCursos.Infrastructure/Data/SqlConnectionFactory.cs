using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace SistemaCursos.Infrastructure.Data
{
    public class SqlConnectionFactory
    {
        private readonly IConfiguration _configuration;
        public SqlConnectionFactory(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public IDbConnection CrearConexion()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            return new SqlConnection(connectionString);
        }
    }

}
