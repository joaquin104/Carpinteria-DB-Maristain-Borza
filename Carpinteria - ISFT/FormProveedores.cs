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
    public partial class FormProveedores : Form
    {
        // Variable global para recordar el ID del cliente que estamos editando
        private int idProveedorSeleccionado = 0;
        public FormProveedores()
        {
            InitializeComponent();
        }


        private void label2_Click(object sender, EventArgs e)
        {

        }
        // Método para refrescar la lista de clientes
        private void CargarProveedores()
        {
            try
            {
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // Buscamos todos los clientes que estén dados de Alta
                string consulta = "SELECT id_proveedor AS 'ID', nombre_proveedor AS 'Proveedor', contacto AS 'Contacto', material_vende AS 'Material', precio AS 'Precio' FROM proveedores";

                // El DataAdapter es un puente especial que trae bloques de datos enteros (ideal para grillas)
                MySqlConnector.MySqlDataAdapter adaptador = new MySqlConnector.MySqlDataAdapter(consulta, conexionAbierta);

                // El DataTable funciona como una tabla virtual en la memoria RAM
                System.Data.DataTable tablaVirtual = new System.Data.DataTable();

                // Llenamos la tabla virtual con los datos que trajo el adaptador
                adaptador.Fill(tablaVirtual);

                // Le pegamos la tabla virtual a nuestra grilla visual
                dgvProveedores.DataSource = tablaVirtual;

                bd.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la lista: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            // 1. Validar que el nombre no esté vacío (como mínimo necesitamos saber quién es)
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre del proveedor es obligatorio.", "Faltan datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Cortamos la ejecución acá
            }

            try
            {
                // 2. Preparamos la conexión
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // 3. Armamos la consulta INSERT. 
                // Nota: El campo 'id_cliente' se genera solo (AUTO_INCREMENT) y el 'estado' se pone en 'Alta' por defecto.
                string consulta = "INSERT INTO proveedores (nombre_proveedor, contacto, material_vende, precio) VALUES (@nombre, @contacto, @material, @precio)";
                MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);

                // 4. Asignamos los valores de las cajas de texto a los parámetros
                comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@contacto", txtContacto.Text.Trim());
                comando.Parameters.AddWithValue("@material", txtMaterial.Text.Trim());
                comando.Parameters.AddWithValue("@precio", Convert.ToDecimal(txtPrecio.Text.Trim()));

                // 5. Ejecutamos la consulta. 
                // A diferencia de ExecuteScalar() que usamos en el Login, ExecuteNonQuery() se usa para INSERT, UPDATE y DELETE.
                comando.ExecuteNonQuery();

                // 6. Damos feedback al usuario y limpiamos la pantalla para el siguiente cliente
                MessageBox.Show("¡Proveedor guardado con éxito!", "Registro exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtNombre.Clear();
                txtContacto.Clear();
                txtMaterial.Clear();
                txtPrecio.Clear();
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

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            // 1. Verificamos que se haya seleccionado un cliente previamente
            if (idProveedorSeleccionado == 0)
            {
                MessageBox.Show("Por favor, hacé doble clic sobre un proveedor en la tabla para modificarlo.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validamos que no hayan dejado el nombre vacío por error
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre del proveedor no puede estar vacío.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Conexion bd = new Conexion();
                MySqlConnection conexionAbierta = bd.AbrirConexion();

                // 3. Armamos la consulta UPDATE filtrando por el ID seleccionado
                string consulta = "UPDATE proveedores SET nombre=@nombre, direccion=@direccion, telefono=@telefono, email=@email WHERE id_proveedor=@id";
                MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);

                comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                comando.Parameters.AddWithValue("@contacto", txtContacto.Text.Trim());
                comando.Parameters.AddWithValue("@material", txtMaterial.Text.Trim());
                comando.Parameters.AddWithValue("@precio", Convert.ToDecimal(txtPrecio.Text.Trim()));
                comando.Parameters.AddWithValue("@id", idProveedorSeleccionado);

                // 4. Ejecutamos la actualización
                comando.ExecuteNonQuery();

                MessageBox.Show("¡Proveedor modificado con éxito!", "Actualización exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 5. Limpiamos las cajas, reseteamos la variable y actualizamos la tabla
                txtNombre.Clear();
                txtContacto.Clear();
                txtMaterial.Clear();
                txtPrecio.Clear();
                idProveedorSeleccionado = 0; // Olvidamos el ID porque ya terminamos

                CargarProveedores(); // Refrescamos la grilla para ver el cambio

                bd.CerrarConexion();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBaja_Click_1(object sender, EventArgs e)
        {
            // 1. Verificamos que se haya seleccionado un cliente previamente
            if (idProveedorSeleccionado == 0)
            {
                MessageBox.Show("Por favor, hacé doble clic sobre un proveedor en la tabla para darlo de baja.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Pedimos confirmación al usuario (¡Siempre es buena práctica!)
            DialogResult respuesta = MessageBox.Show("¿Estás seguro que querés dar de baja a este proveedor?", "Confirmar Baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    Conexion bd = new Conexion();
                    MySqlConnection conexionAbierta = bd.AbrirConexion();

                    // 3. Baja Lógica: No hacemos un DELETE, solo actualizamos el estado a 'Baja'
                    string consulta = "DELETE FROM proveedores WHERE id_proveedor = @id";
                    MySqlCommand comando = new MySqlCommand(consulta, conexionAbierta);
                    comando.Parameters.AddWithValue("@id", idProveedorSeleccionado);

                    // 4. Ejecutamos la consulta
                    comando.ExecuteNonQuery();

                    MessageBox.Show("¡Proveedor dado de baja con éxito!", "Proceso finalizado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. Limpiamos las cajas y reseteamos la memoria
                    txtNombre.Clear();
                    txtContacto.Clear();
                    txtMaterial.Clear();
                    txtPrecio.Clear();
                    idProveedorSeleccionado = 0;

                    // 6. Refrescamos la grilla. Como la consulta original solo busca los de estado 'Alta', 
                    // este cliente va a desaparecer visualmente de la tabla.
                    CargarProveedores();

                    bd.CerrarConexion();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al dar de baja: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FormProveedores_Load_1(object sender, EventArgs e)
        {
            CargarProveedores(); // Llena la grilla apenas arranca
        }

        private void dgvProveedores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificamos que se haya hecho clic en una fila válida (y no en los títulos)
            if (e.RowIndex >= 0)
            {
                // Guardamos el ID del cliente en nuestra variable de memoria
                idProveedorSeleccionado = Convert.ToInt32(dgvProveedores.Rows[e.RowIndex].Cells["ID"].Value);

                // Rellenamos las cajas de texto con los datos de esa fila
                txtNombre.Text = dgvProveedores.Rows[e.RowIndex].Cells["Proveedor"].Value.ToString();
                txtContacto.Text = dgvProveedores.Rows[e.RowIndex].Cells["Contacto"].Value.ToString();
                txtMaterial.Text = dgvProveedores.Rows[e.RowIndex].Cells["Material"].Value.ToString();
                txtPrecio.Text = dgvProveedores.Rows[e.RowIndex].Cells["Precio"].Value.ToString();
            }
        }
    }
}
