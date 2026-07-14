using System;
using System.Data;
using MySqlConnector; // Importamos la librería que instalamos

namespace Carpinteria___ISFT
{
    public class Conexion
    {
        // Cadena de conexión (Configuración por defecto de XAMPP)
        // Nota: En XAMPP el usuario por defecto es 'root' y no tiene contraseña (pwd=)
        private string cadenaConexion = "server=localhost;database=carpinteria_db;uid=root;pwd=;";

        protected MySqlConnection conexion;

        // Método para abrir la conexión a la base de datos
        public MySqlConnection AbrirConexion()
        {
            try
            {
                conexion = new MySqlConnection(cadenaConexion);
                if (conexion.State == ConnectionState.Closed)
                {
                    conexion.Open();
                }
                return conexion;
            }
            catch (MySqlException ex)
            {
                // Si hay un error (ej: XAMPP apagado), lo captura acá
                throw new Exception("Error al conectar con la base de datos: " + ex.Message);
            }
        }

        // Método para cerrar la conexión y liberar memoria
        public void CerrarConexion()
        {
            try
            {
                if (conexion != null && conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
            catch (MySqlException ex)
            {
                throw new Exception("Error al cerrar la conexión: " + ex.Message);
            }
        }
    }
}