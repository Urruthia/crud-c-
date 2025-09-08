using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;
using System.Data;
using AppC_.Logica;
using System.Windows.Forms;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataAdapter = Microsoft.Data.SqlClient.SqlDataAdapter;
namespace AppC_.Datos
{
    internal class Dusuarios
    {

        public bool insertar(lusuarios parametros)
        {
			try
			{
				CONEXIONMAESTRA.abrir();
				Microsoft.Data.SqlClient.SqlCommand cmd = new Microsoft.Data.SqlClient.SqlCommand("insertar_Usuarios", CONEXIONMAESTRA.conexion);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@Login",parametros.login);
                cmd.Parameters.AddWithValue("@Password", parametros.password);
                cmd.Parameters.AddWithValue("@Icono", parametros.Icono);
				cmd.ExecuteNonQuery();
				return true;

            }
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				return false;
				
			}
			finally
			{
				CONEXIONMAESTRA.cerrar();
			}
        }

		public bool editar_Usuario(lusuarios parametros)
		{
			try
			{
				CONEXIONMAESTRA.abrir();
				SqlCommand cmd = new SqlCommand("editar_Usuarios",CONEXIONMAESTRA.conexion);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@idUsuario",parametros.idUsuario);
                cmd.Parameters.AddWithValue("@Login", parametros.login);
                cmd.Parameters.AddWithValue("@Password", parametros.password);
                cmd.Parameters.AddWithValue("@Icono ", parametros.Icono);
				cmd.ExecuteNonQuery();
				return true;
            }
			catch (Exception ex)
			{

                MessageBox.Show(ex.Message);
                return false;
            }
			finally
			{
				CONEXIONMAESTRA.cerrar();
			}

		}

		public bool eliminar_Usuario(lusuarios parametros)
		{
			try
			{
				CONEXIONMAESTRA.abrir();
				SqlCommand cmd = new SqlCommand("eliminar_Usuarios", CONEXIONMAESTRA.conexion);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@idUsuario",parametros.idUsuario);
				cmd.ExecuteNonQuery();
				return true;
			}
			catch (Exception ex)
			{

				MessageBox.Show (ex.Message); 
				return false ;

			}
			finally
			{
				CONEXIONMAESTRA.cerrar();
			}

		}

		public bool eliminar_todos()
		{
			try
			{
				CONEXIONMAESTRA.abrir();
				SqlCommand cmd = new SqlCommand("DELETE FROM Usuarios",CONEXIONMAESTRA.conexion);
				cmd.ExecuteNonQuery ();
				return true;
			}
			catch (Exception ex)
			{

				MessageBox.Show(ex.Message );
				return false;
			}
			finally
			{
				CONEXIONMAESTRA.cerrar();
			}
		}

		public void mostrarUsuario(ref DataTable dataTable)
		{
			try
			{
             
                CONEXIONMAESTRA.abrir();
				SqlDataAdapter da = new SqlDataAdapter("mostrar_Usuarios",CONEXIONMAESTRA.conexion);
				da.Fill(dataTable);
			}
			catch (Exception ex)
			{

				MessageBox.Show(ex.Message);
              
            }
			finally
			{
				CONEXIONMAESTRA.cerrar ();
			}
		}

		public void buscar_Usuario(ref DataTable dataTable, string buscador)
		{
			try
			{
				CONEXIONMAESTRA.abrir();
				SqlDataAdapter d = new SqlDataAdapter("BuscarUsuarios",CONEXIONMAESTRA.conexion);
				d.SelectCommand.CommandType= CommandType.StoredProcedure;
				d.SelectCommand.Parameters.AddWithValue("@Buscador",buscador);
				d.Fill(dataTable);
			}
			catch (Exception ex)
			{

				MessageBox.Show(ex.Message);
				
			}
			finally
			{
                CONEXIONMAESTRA.cerrar();
            }
		}
    }
}
