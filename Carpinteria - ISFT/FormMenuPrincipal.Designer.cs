namespace Carpinteria___ISFT
{
    partial class FormMenuPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            Productos = new Button();
            Proveedores = new Button();
            Clientes = new Button();
            button7 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.WindowFrame;
            panel1.Controls.Add(button6);
            panel1.Controls.Add(button5);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(Productos);
            panel1.Controls.Add(Proveedores);
            panel1.Controls.Add(Clientes);
            panel1.Location = new Point(23, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(147, 467);
            panel1.TabIndex = 0;
            // 
            // button6
            // 
            button6.Location = new Point(27, 339);
            button6.Name = "button6";
            button6.Size = new Size(87, 38);
            button6.TabIndex = 0;
            button6.Text = "Envios";
            button6.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(27, 279);
            button5.Name = "button5";
            button5.Size = new Size(87, 38);
            button5.TabIndex = 0;
            button5.Text = "Ventas";
            button5.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(27, 215);
            button4.Name = "button4";
            button4.Size = new Size(87, 38);
            button4.TabIndex = 0;
            button4.Text = "Inventario";
            button4.UseVisualStyleBackColor = true;
            // 
            // Productos
            // 
            Productos.Location = new Point(27, 149);
            Productos.Name = "Productos";
            Productos.Size = new Size(87, 38);
            Productos.TabIndex = 0;
            Productos.Text = "Productos";
            Productos.UseVisualStyleBackColor = true;
            Productos.Click += Productos_Click;
            // 
            // Proveedores
            // 
            Proveedores.Location = new Point(27, 86);
            Proveedores.Name = "Proveedores";
            Proveedores.Size = new Size(87, 38);
            Proveedores.TabIndex = 0;
            Proveedores.Text = "Proveedores";
            Proveedores.UseVisualStyleBackColor = true;
            Proveedores.Click += Proveedores_Click;
            // 
            // Clientes
            // 
            Clientes.Location = new Point(27, 26);
            Clientes.Name = "Clientes";
            Clientes.Size = new Size(87, 38);
            Clientes.TabIndex = 0;
            Clientes.Text = "Clientes";
            Clientes.UseVisualStyleBackColor = true;
            Clientes.Click += Clientes_Click;
            // 
            // button7
            // 
            button7.Location = new Point(50, 414);
            button7.Name = "button7";
            button7.Size = new Size(87, 38);
            button7.TabIndex = 0;
            button7.Text = "Produccion";
            button7.UseVisualStyleBackColor = true;
            // 
            // FormMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 488);
            Controls.Add(button7);
            Controls.Add(panel1);
            Name = "FormMenuPrincipal";
            Text = "FormMenuPrincipal";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button button6;
        private Button button5;
        private Button button4;
        private Button Productos;
        private Button Proveedores;
        private Button Clientes;
        private Button button7;
    }
}