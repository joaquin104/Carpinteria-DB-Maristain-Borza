namespace Carpinteria___ISFT
{
    partial class FormProveedores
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNombre = new TextBox();
            txtContacto = new TextBox();
            txtMaterial = new TextBox();
            txtPrecio = new TextBox();
            btnBaja = new Button();
            btnModificar = new Button();
            btnGuardar = new Button();
            dgvProveedores = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProveedores).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(100, 55);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(100, 120);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 0;
            label2.Text = "Contacto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(100, 195);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 0;
            label3.Text = "Material";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(100, 260);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 0;
            label4.Text = "Precio";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(73, 83);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 1;
            // 
            // txtContacto
            // 
            txtContacto.Location = new Point(73, 149);
            txtContacto.Name = "txtContacto";
            txtContacto.Size = new Size(100, 23);
            txtContacto.TabIndex = 1;
            // 
            // txtMaterial
            // 
            txtMaterial.Location = new Point(73, 221);
            txtMaterial.Name = "txtMaterial";
            txtMaterial.Size = new Size(100, 23);
            txtMaterial.TabIndex = 1;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(73, 287);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(100, 23);
            txtPrecio.TabIndex = 1;
            // 
            // btnBaja
            // 
            btnBaja.BackColor = SystemColors.ControlDarkDark;
            btnBaja.Location = new Point(73, 379);
            btnBaja.Name = "btnBaja";
            btnBaja.Size = new Size(75, 23);
            btnBaja.TabIndex = 8;
            btnBaja.Text = "Borrar";
            btnBaja.UseVisualStyleBackColor = false;
            btnBaja.Click += btnBaja_Click_1;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(121, 328);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(121, 36);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Modificar Cliente";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click_1;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(11, 328);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(104, 36);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "Guardar Cliente";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // dgvProveedores
            // 
            dgvProveedores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProveedores.Location = new Point(248, 41);
            dgvProveedores.Name = "dgvProveedores";
            dgvProveedores.Size = new Size(580, 323);
            dgvProveedores.TabIndex = 9;
            dgvProveedores.CellDoubleClick += dgvProveedores_CellDoubleClick;
            // 
            // FormProveedores
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(855, 425);
            Controls.Add(dgvProveedores);
            Controls.Add(btnBaja);
            Controls.Add(btnModificar);
            Controls.Add(btnGuardar);
            Controls.Add(txtPrecio);
            Controls.Add(txtMaterial);
            Controls.Add(txtContacto);
            Controls.Add(txtNombre);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormProveedores";
            Text = "FormProveedores";
            Load += FormProveedores_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvProveedores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNombre;
        private TextBox txtContacto;
        private TextBox txtMaterial;
        private TextBox txtPrecio;
        private Button btnBaja;
        private Button btnModificar;
        private Button btnGuardar;
        private DataGridView dgvProveedores;
    }
}