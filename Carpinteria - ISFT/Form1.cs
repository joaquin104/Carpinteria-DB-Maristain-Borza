using MySqlConnector;
using System;
using System.Windows.Forms;



namespace Carpinteria___ISFT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Instanciamos nuestra clase de conexión para probar
            Conexion bd = new Conexion();
            try
            {
                bd.AbrirConexion();
                MessageBox.Show("¡Conexion exitosa a la base de datos de la carpinteria!", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bd.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            //1 Validacion de campos vacios
            if (txtUsuario.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Porfavor, completa ambos campos.", "Atencion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Cortamos la ejecucion aca, no seguimos avanzando
            }
            try
            {
                // 2 instanciamos la conexion y la abrimos
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // 3 Armamos la consulta SQL usando parametros (@usuario y @clave) por seguridad
                string consulta = "SELECT COUNT(*) FROM usuarios WHERE username = @usuario AND @password = @password";
                MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);

                // aca le pasamos de forma segura lo que el usuario escribio en las cjaas de texto
                comando.Parameters.AddWithValue("@usuario", txtUsuario.Text.Trim());
                comando.Parameters.AddWithValue("@password", txtPassword.Text.Trim());

                // 4 Ejecutamos la consulta. ExecuteScalar() devuelve la primera columna de la primera fila
                int coincidencias = Convert.ToInt32(comando.ExecuteScalar());

                // 5 Evaluamos el resultado
                if (coincidencias > 0)
                {
                    MessageBox.Show("Bienvenido al progrmaa!", "Ingreso Exitosoo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Acá más adelante ocultaremos este form y abriremos el Menú Principal
                this.Hide();
                FormMenuPrincipal menu = new FormMenuPrincipal();
                menu.Show();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear(); // Limpiamos la clave para que vuelta a intentar
                    txtUsuario.Focus(); // Ponemos el cursos en el usuario
                }

                bd.CerrarConexion();
            }
catch (MySqlException ex) // Captura específicamente errores de la Base de Datos
{
    MessageBox.Show("Error MySQL N° " + ex.Number + "\n\nDetalle: " + ex.Message, "Diagnóstico MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
catch (Exception ex) // Captura cualquier otro error de C#
{
    MessageBox.Show("Error General: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
        }
    }
}
