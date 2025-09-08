using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;
using System.Data;
namespace AppC_.Datos
{
    public class CONEXIONMAESTRA
    {

        public static Microsoft.Data.SqlClient.SqlConnection conexion = new Microsoft.Data.SqlClient.SqlConnection("Server=DESKTOP-0A5BCVQ\\SQLEXPRESS;Database=BASEPILOTO;Integrated Security=True;TrustServerCertificate=True"); 

        public static void abrir()
        {
            if (conexion.State.Equals(ConnectionState.Closed))
            {
                conexion.Open();
            }
        }
        public static void cerrar()
        {
            if (conexion.State.Equals(ConnectionState.Open))
            {
                conexion.Close();
            }
        }
    }
}
