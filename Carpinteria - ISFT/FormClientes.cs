using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Carpinteria___ISFT
{

    public partial class FormClientes : Form
    {
        // Variable global para recordar el ID del cliente que estamos editando
        private int idClienteSeleccionado = 0;
        public FormClientes()
        {
            InitializeComponent();
        }

        private void FormClientes_Load(object sender, EventArgs e)
        {
            CargarClientes(); // Llena la grilla apenas arranca
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        // Método para refrescar la lista de clientes
        private void CargarClientes()
        {
            try
            {
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // Buscamos todos los clientes que estén dados de Alta
                string consulta = "SELECT id_cliente AS 'ID', nombre AS 'Nombre', direccion AS 'Dirección', telefono AS 'Teléfono', email AS 'Email' FROM clientes WHERE estado = 'Alta'";

                // El DataAdapter es un puente especial que trae bloques de datos enteros (ideal para grillas)
                MySqlConnector.MySqlDataAdapter adaptador = new MySqlConnector.MySqlDataAdapter(consulta, conexionAbierta);

                // El DataTable funciona como una tabla virtual en la memoria RAM
                System.Data.DataTable tablaVirtual = new System.Data.DataTable();

                // Llenamos la tabla virtual con los datos que trajo el adaptador
                adaptador.Fill(tablaVirtual);

                // Le pegamos la tabla virtual a nuestra grilla visual
                dgvClientes.DataSource = tablaVirtual;

                bd.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // 1. Validar que el nombre no esté vacío (como mínimo necesitamos saber quién es)
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre del cliente es obligatorio.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Cortamos la ejecución acá
            }

            try
            {
                // 2. Preparamos la conexión
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // 3. Armamos la consulta INSERT. 
                // Nota: El campo 'id_cliente' se genera solo (AUTO_INCREMENT) y el 'estado' se pone en 'Alta' por defecto.
                string consulta = "INSERT INTO clientes (nombre, direccion, telefono, email) VALUES (@nombre, @direccion, @telefono, @email)";
                MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);

                // 4. Asignamos los valores de las cajas de texto a los parámetros
                comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@direccion", txtDireccion.Text.Trim());
                comando.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                comando.Parameters.AddWithValue("@email", txtEmail.Text.Trim());

                // 5. Ejecutamos la consulta. 
                // A diferencia de ExecuteScalar() que usamos en el Login, ExecuteNonQuery() se usa para INSERT, UPDATE y DELETE.
                comando.ExecuteNonQuery();

                // 6. Damos feedback al usuario y limpiamos la pantalla para el siguiente cliente
                MessageBox.Show("¡Cliente guardado con éxito!", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                txtDireccion.Clear();
                txtTelefono.Clear();
                txtEmail.Clear();
                txtNombre.Focus(); // Volvemos a poner el cursor en el nombre

                bd.CerrarConexion();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Error de Base de Datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error General: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificamos que se haya hecho clic en una fila válida (y no en los títulos)
            if (e.RowIndex >= 0)
            {
                // Guardamos el ID del cliente en nuestra variable de memoria
                idClienteSeleccionado = Convert.ToInt32(dgvClientes.Rows[e.RowIndex].Cells["ID"].Value);

                // Rellenamos las cajas de texto con los datos de esa fila
                txtNombre.Text = dgvClientes.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtDireccion.Text = dgvClientes.Rows[e.RowIndex].Cells["Dirección"].Value.ToString();
                txtTelefono.Text = dgvClientes.Rows[e.RowIndex].Cells["Teléfono"].Value.ToString();
                txtEmail.Text = dgvClientes.Rows[e.RowIndex].Cells["Email"].Value.ToString();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            // 1. Verificamos que se haya seleccionado un cliente previamente
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Por favor, hacé doble clic sobre un cliente en la tabla para modificarlo.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validamos que no hayan dejado el nombre vacío por error
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre del cliente no puede estar vacío.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // 3. Armamos la consulta UPDATE filtrando por el ID seleccionado
                string consulta = "UPDATE clientes SET nombre=@nombre, direccion=@direccion, telefono=@telefono, email=@email WHERE id_cliente=@id";
                MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);

                comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@direccion", txtDireccion.Text.Trim());
                comando.Parameters.AddWithValue("@telefono", txtTelefono.Text.Trim());
                comando.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                comando.Parameters.AddWithValue("@id", idClienteSeleccionado);

                // 4. Ejecutamos la actualización
                comando.ExecuteNonQuery();

                MessageBox.Show("¡Cliente modificado con éxito!", "Actualización exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 5. Limpiamos las cajas, reseteamos la variable y actualizamos la tabla
                txtNombre.Clear();
                txtDireccion.Clear();
                txtTelefono.Clear();
                txtEmail.Clear();
                idClienteSeleccionado = 0; // Olvidamos el ID porque ya terminamos

                CargarClientes(); // Refrescamos la grilla para ver el cambio

                bd.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            // 1. Verificamos que se haya seleccionado un cliente previamente
            if (idClienteSeleccionado == 0)
            {
                MessageBox.Show("Por favor, hacé doble clic sobre un cliente en la tabla para darlo de baja.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Pedimos confirmación al usuario (¡Siempre es buena práctica!)
            DialogResult respuesta = MessageBox.Show("¿Estás seguro que querés dar de baja a este cliente?", "Confirmar Baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    Conexion bd = new Conexion();
                    MySqlConnection conexionAbierta = bd.AbrirConexion();

                    // 3. Baja Lógica: No hacemos un DELETE, solo actualizamos el estado a 'Baja'
                    string consulta = "UPDATE clientes SET estado = 'Baja' WHERE id_cliente = @id";
                    MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);
                    comando.Parameters.AddWithValue("@id", idClienteSeleccionado);

                    // 4. Ejecutamos la consulta
                    comando.ExecuteNonQuery();

                    MessageBox.Show("¡Cliente dado de baja con éxito!", "Proceso finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. Limpiamos las cajas y reseteamos la memoria
                    txtNombre.Clear();
                    txtDireccion.Clear();
                    txtTelefono.Clear();
                    txtEmail.Clear();
                    idClienteSeleccionado = 0;

                    // 6. Refrescamos la grilla. Como la consulta original solo busca los de estado 'Alta', 
                    // este cliente va a desaparecer visualmente de la tabla.
                    CargarClientes();

                    bd.CerrarConexion();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al dar de baja: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
