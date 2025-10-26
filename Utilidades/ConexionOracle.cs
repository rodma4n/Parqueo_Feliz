using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parqueo_Feliz.Utilidades
{
    internal class ConexionOracle
    {
        private static readonly string cadenaConexion =
        "User Id=UMGPARQUEO;Password=1234;Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=127.0.0.1)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=XEPDB1)))";
        public static OracleConnection ObtenerConexion()
        {
            OracleConnection conexion = new OracleConnection(cadenaConexion);
            try
            {
                conexion.Open();
                return conexion;
            }
            catch (OracleException ex)
            {
                throw new Exception($"Error al conectar con Oracle: {ex.Message}");
            }
        }
    }
}



