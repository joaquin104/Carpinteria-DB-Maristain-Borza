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
    public partial class FormProductos : Form
    {
        private int idProductoSeleccionado = 0;
        public FormProductos()
        {
            InitializeComponent();
        }

        //private void FormClientes_Load(object sender, EventArgs e)
        //{
        //     CargarClientes(); // Llena la grilla apenas arranca
        // }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        // Método para refrescar la lista de clientes
        private void CargarProductos()
        {
            try
            {
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // Buscamos todos los clientes que estén dados de Alta
                string consulta = "SELECT id_producto AS 'ID', nombre AS 'Nombre', tipo AS 'Tipo', precio AS 'Precio', stock AS 'Stock' FROM productos";

                // El DataAdapter es un puente especial que trae bloques de datos enteros (ideal para grillas)
                MySqlConnector.MySqlDataAdapter adaptador = new MySqlConnector.MySqlDataAdapter(consulta, conexionAbierta);

                // El DataTable funciona como una tabla virtual en la memoria RAM
                System.Data.DataTable tablaVirtual = new System.Data.DataTable();

                // Llenamos la tabla virtual con los datos que trajo el adaptador
                adaptador.Fill(tablaVirtual);

                // Le pegamos la tabla virtual a nuestra grilla visual
                dgvProductos.DataSource = tablaVirtual;

                bd.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {

        }

        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificamos que se haya hecho clic en una fila válida (y no en los títulos)
            if (e.RowIndex >= 0)
            {
                // Guardamos el ID del cliente en nuestra variable de memoria
                idProductoSeleccionado = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["ID"].Value);

                // Rellenamos las cajas de texto con los datos de esa fila
                txtNombre.Text = dgvProductos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtTipo.Text = dgvProductos.Rows[e.RowIndex].Cells["Tipo"].Value.ToString();
                txtPrecio.Text = dgvProductos.Rows[e.RowIndex].Cells["Precio"].Value.ToString();
                txtStock.Text = dgvProductos.Rows[e.RowIndex].Cells["Stock"].Value.ToString();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            // 1. Validar que el nombre no esté vacío (como mínimo necesitamos saber quién es)
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Cortamos la ejecución acá
            }

            try
            {
                // 2. Preparamos la conexión
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // 3. Armamos la consulta INSERT. 
                // Nota: El campo 'id_cliente' se genera solo (AUTO_INCREMENT) y el 'estado' se pone en 'Alta' por defecto.
                string consulta = "INSERT INTO productos (nombre, tipo, precio, stock) VALUES (@nombre, @tipo, @precio, @stock)";
                MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);

                // 4. Asignamos los valores de las cajas de texto a los parámetros
                comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@tipo", txtTipo.Text.Trim());
                comando.Parameters.AddWithValue("@precio", txtPrecio.Text.Trim());
                comando.Parameters.AddWithValue("@stock", txtStock.Text.Trim());

                // 5. Ejecutamos la consulta. 
                // A diferencia de ExecuteScalar() que usamos en el Login, ExecuteNonQuery() se usa para INSERT, UPDATE y DELETE.
                comando.ExecuteNonQuery();

                // 6. Damos feedback al usuario y limpiamos la pantalla para el siguiente cliente
                MessageBox.Show("¡Producto guardado con éxito!", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                txtTipo.Clear();
                txtPrecio.Clear();
                txtStock.Clear();
                txtNombre.Focus(); // Volvemos a poner el cursor en el nombre

                CargarProductos();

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

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            // 1. Verificamos que se haya seleccionado un cliente previamente
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Por favor, hacé doble clic sobre un producto en la tabla para modificarlo.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validamos que no hayan dejado el nombre vacío por error
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre del producto no puede estar vacío.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // 3. Armamos la consulta UPDATE filtrando por el ID seleccionado
                string consulta = "UPDATE productos SET nombre=@nombre, tipo=@tipo, precio=@precio, stock=@stock WHERE id_producto=@id";
                MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);

                comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@tipo", txtTipo.Text.Trim());
                comando.Parameters.AddWithValue("@precio", txtPrecio.Text.Trim());
                comando.Parameters.AddWithValue("@stock", txtStock.Text.Trim());
                comando.Parameters.AddWithValue("@id", idProductoSeleccionado);

                // 4. Ejecutamos la actualización
                comando.ExecuteNonQuery();

                MessageBox.Show("¡Producto modificado con éxito!", "Actualización exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 5. Limpiamos las cajas, reseteamos la variable y actualizamos la tabla
                txtNombre.Clear();
                txtTipo.Clear();
                txtPrecio.Clear();
                txtStock.Clear();
                idProductoSeleccionado = 0; // Olvidamos el ID porque ya terminamos

                CargarProductos(); // Refrescamos la grilla para ver el cambio

                bd.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            // 1. Verificamos que se haya seleccionado un cliente previamente
            if (idProductoSeleccionado == 0)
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
                    string consulta = "DELETE FROM productos WHERE id_producto = @id";
                    MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);
                    comando.Parameters.AddWithValue("@id", idProductoSeleccionado);

                    // 4. Ejecutamos la consulta
                    comando.ExecuteNonQuery();

                    MessageBox.Show("¡Cliente dado de baja con éxito!", "Proceso finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. Limpiamos las cajas y reseteamos la memoria
                    txtNombre.Clear();
                    txtTipo.Clear();
                    txtPrecio.Clear();
                    txtStock.Clear();
                    idProductoSeleccionado = 0;

                    // 6. Refrescamos la grilla. Como la consulta original solo busca los de estado 'Alta', 
                    // este cliente va a desaparecer visualmente de la tabla.
                    CargarProductos();

                    bd.CerrarConexion();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al dar de baja: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificamos que se haya hecho clic en una fila válida (y no en los títulos de arriba)
            if (e.RowIndex >= 0)
            {
                // Guardamos el ID del producto en nuestra variable
                idProductoSeleccionado = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["ID"].Value);

                // Pasamos los datos de las columnas a cada TextBox correspondiente
                txtNombre.Text = dgvProductos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtTipo.Text = dgvProductos.Rows[e.RowIndex].Cells["Tipo"].Value.ToString();
                txtPrecio.Text = dgvProductos.Rows[e.RowIndex].Cells["Precio"].Value.ToString();
                txtStock.Text = dgvProductos.Rows[e.RowIndex].Cells["Stock"].Value.ToString();
            }
        }

        private void FormProductos_Load(object sender, EventArgs e)
        {
            CargarProductos();
        }
    }
}
