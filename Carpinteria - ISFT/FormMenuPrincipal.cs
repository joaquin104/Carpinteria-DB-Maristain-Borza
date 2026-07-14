using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Carpinteria___ISFT
{
    public partial class FormMenuPrincipal : Form
    {
        public FormMenuPrincipal()
        {
            InitializeComponent();
        }

        private void Clientes_Click(object sender, EventArgs e)
        {
            FormClientes pantallaClientes = new FormClientes();
            pantallaClientes.ShowDialog(); // Usamos ShowDialog para que se abra por encima del menú
        }

        private void Productos_Click(object sender, EventArgs e)
        {
            FormProductos pantallaProductos = new FormProductos();
            pantallaProductos.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void Proveedores_Click(object sender, EventArgs e)
        {
            FormProveedores pantallaProveedores = new FormProveedores();
            pantallaProveedores.ShowDialog();
        }
    }
}
