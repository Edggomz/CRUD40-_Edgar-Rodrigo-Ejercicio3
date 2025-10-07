namespace Vistas.Formularios
{
    partial class frmRegistroUsuario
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistroUsuario));
            this.lblNombre = new System.Windows.Forms.Label();
            this.btnIniciarSesion = new System.Windows.Forms.Button();
            this.txtNombreUsuario = new System.Windows.Forms.TextBox();
            this.lblAsignarRol = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbRoles = new System.Windows.Forms.ComboBox();
            this.txtContraseña = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tbRegistrarUsuario = new System.Windows.Forms.TabPage();
            this.tbActualizarUsuario = new System.Windows.Forms.TabPage();
            this.txtContrasenaActualizar = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtEmailActualizar = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNombreActualizar = new System.Windows.Forms.TextBox();
            this.cbRolActualizar = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvActualizar = new System.Windows.Forms.DataGridView();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.errorProvider2 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tbRegistrarUsuario.SuspendLayout();
            this.tbActualizarUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActualizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider2)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(310, 21);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(157, 18);
            this.lblNombre.TabIndex = 42;
            this.lblNombre.Text = "Nombre de usuario:";
            // 
            // btnIniciarSesion
            // 
            this.btnIniciarSesion.BackColor = System.Drawing.Color.SeaGreen;
            this.btnIniciarSesion.Location = new System.Drawing.Point(326, 349);
            this.btnIniciarSesion.Name = "btnIniciarSesion";
            this.btnIniciarSesion.Size = new System.Drawing.Size(141, 35);
            this.btnIniciarSesion.TabIndex = 38;
            this.btnIniciarSesion.Text = "Crear Cuenta";
            this.btnIniciarSesion.UseVisualStyleBackColor = false;
            this.btnIniciarSesion.Click += new System.EventHandler(this.btnIniciarSesion_Click);
            // 
            // txtNombreUsuario
            // 
            this.txtNombreUsuario.Location = new System.Drawing.Point(277, 62);
            this.txtNombreUsuario.Name = "txtNombreUsuario";
            this.txtNombreUsuario.Size = new System.Drawing.Size(221, 20);
            this.txtNombreUsuario.TabIndex = 40;
            // 
            // lblAsignarRol
            // 
            this.lblAsignarRol.AutoSize = true;
            this.lblAsignarRol.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAsignarRol.Location = new System.Drawing.Point(332, 274);
            this.lblAsignarRol.Name = "lblAsignarRol";
            this.lblAsignarRol.Size = new System.Drawing.Size(100, 18);
            this.lblAsignarRol.TabIndex = 41;
            this.lblAsignarRol.Text = "Asignar Rol:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(310, 107);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(157, 18);
            this.label4.TabIndex = 36;
            this.label4.Text = "Correo Electronico:";
            // 
            // cmbRoles
            // 
            this.cmbRoles.FormattingEnabled = true;
            this.cmbRoles.Location = new System.Drawing.Point(276, 308);
            this.cmbRoles.Name = "cmbRoles";
            this.cmbRoles.Size = new System.Drawing.Size(221, 21);
            this.cmbRoles.TabIndex = 39;
            // 
            // txtContraseña
            // 
            this.txtContraseña.Location = new System.Drawing.Point(276, 229);
            this.txtContraseña.Name = "txtContraseña";
            this.txtContraseña.Size = new System.Drawing.Size(221, 20);
            this.txtContraseña.TabIndex = 35;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(332, 189);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 18);
            this.label5.TabIndex = 37;
            this.label5.Text = "Contraseña:";
            // 
            // txtCorreo
            // 
            this.txtCorreo.Location = new System.Drawing.Point(277, 155);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(221, 20);
            this.txtCorreo.TabIndex = 34;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tbRegistrarUsuario);
            this.tabControl1.Controls.Add(this.tbActualizarUsuario);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 44;
            // 
            // tbRegistrarUsuario
            // 
            this.tbRegistrarUsuario.Controls.Add(this.txtContraseña);
            this.tbRegistrarUsuario.Controls.Add(this.lblNombre);
            this.tbRegistrarUsuario.Controls.Add(this.txtCorreo);
            this.tbRegistrarUsuario.Controls.Add(this.btnIniciarSesion);
            this.tbRegistrarUsuario.Controls.Add(this.label5);
            this.tbRegistrarUsuario.Controls.Add(this.txtNombreUsuario);
            this.tbRegistrarUsuario.Controls.Add(this.cmbRoles);
            this.tbRegistrarUsuario.Controls.Add(this.lblAsignarRol);
            this.tbRegistrarUsuario.Controls.Add(this.label4);
            this.tbRegistrarUsuario.Location = new System.Drawing.Point(4, 22);
            this.tbRegistrarUsuario.Name = "tbRegistrarUsuario";
            this.tbRegistrarUsuario.Padding = new System.Windows.Forms.Padding(3);
            this.tbRegistrarUsuario.Size = new System.Drawing.Size(792, 424);
            this.tbRegistrarUsuario.TabIndex = 0;
            this.tbRegistrarUsuario.Text = "Registrar Usuario";
            this.tbRegistrarUsuario.UseVisualStyleBackColor = true;
            // 
            // tbActualizarUsuario
            // 
            this.tbActualizarUsuario.Controls.Add(this.txtContrasenaActualizar);
            this.tbActualizarUsuario.Controls.Add(this.label1);
            this.tbActualizarUsuario.Controls.Add(this.txtEmailActualizar);
            this.tbActualizarUsuario.Controls.Add(this.label2);
            this.tbActualizarUsuario.Controls.Add(this.txtNombreActualizar);
            this.tbActualizarUsuario.Controls.Add(this.cbRolActualizar);
            this.tbActualizarUsuario.Controls.Add(this.label3);
            this.tbActualizarUsuario.Controls.Add(this.label6);
            this.tbActualizarUsuario.Controls.Add(this.dgvActualizar);
            this.tbActualizarUsuario.Controls.Add(this.btnEliminar);
            this.tbActualizarUsuario.Controls.Add(this.btnActualizar);
            this.tbActualizarUsuario.Controls.Add(this.lblBuscar);
            this.tbActualizarUsuario.Controls.Add(this.txtBuscar);
            this.tbActualizarUsuario.Location = new System.Drawing.Point(4, 22);
            this.tbActualizarUsuario.Name = "tbActualizarUsuario";
            this.tbActualizarUsuario.Padding = new System.Windows.Forms.Padding(3);
            this.tbActualizarUsuario.Size = new System.Drawing.Size(792, 424);
            this.tbActualizarUsuario.TabIndex = 1;
            this.tbActualizarUsuario.Text = "Actualizar Usuario";
            this.tbActualizarUsuario.UseVisualStyleBackColor = true;
            // 
            // txtContrasenaActualizar
            // 
            this.txtContrasenaActualizar.Location = new System.Drawing.Point(28, 266);
            this.txtContrasenaActualizar.Name = "txtContrasenaActualizar";
            this.txtContrasenaActualizar.Size = new System.Drawing.Size(221, 20);
            this.txtContrasenaActualizar.TabIndex = 44;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(62, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(157, 18);
            this.label1.TabIndex = 50;
            this.label1.Text = "Nombre de usuario:";
            // 
            // txtEmailActualizar
            // 
            this.txtEmailActualizar.Location = new System.Drawing.Point(29, 192);
            this.txtEmailActualizar.Name = "txtEmailActualizar";
            this.txtEmailActualizar.Size = new System.Drawing.Size(221, 20);
            this.txtEmailActualizar.TabIndex = 43;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(84, 226);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 18);
            this.label2.TabIndex = 46;
            this.label2.Text = "Contraseña:";
            // 
            // txtNombreActualizar
            // 
            this.txtNombreActualizar.Location = new System.Drawing.Point(29, 99);
            this.txtNombreActualizar.Name = "txtNombreActualizar";
            this.txtNombreActualizar.Size = new System.Drawing.Size(221, 20);
            this.txtNombreActualizar.TabIndex = 48;
            // 
            // cbRolActualizar
            // 
            this.cbRolActualizar.FormattingEnabled = true;
            this.cbRolActualizar.Location = new System.Drawing.Point(28, 345);
            this.cbRolActualizar.Name = "cbRolActualizar";
            this.cbRolActualizar.Size = new System.Drawing.Size(221, 21);
            this.cbRolActualizar.TabIndex = 47;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(84, 311);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 18);
            this.label3.TabIndex = 49;
            this.label3.Text = "Asignar Rol:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(62, 144);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(157, 18);
            this.label6.TabIndex = 45;
            this.label6.Text = "Correo Electronico:";
            // 
            // dgvActualizar
            // 
            this.dgvActualizar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActualizar.Location = new System.Drawing.Point(295, 188);
            this.dgvActualizar.Name = "dgvActualizar";
            this.dgvActualizar.Size = new System.Drawing.Size(489, 228);
            this.dgvActualizar.TabIndex = 20;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(582, 145);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(183, 36);
            this.btnEliminar.TabIndex = 19;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(582, 91);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(183, 48);
            this.btnActualizar.TabIndex = 18;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(323, 91);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(40, 13);
            this.lblBuscar.TabIndex = 17;
            this.lblBuscar.Text = "Buscar";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(317, 131);
            this.txtBuscar.Multiline = true;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(183, 31);
            this.txtBuscar.TabIndex = 16;
            // 
            // errorProvider2
            // 
            this.errorProvider2.ContainerControl = this;
            // 
            // frmRegistroUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmRegistroUsuario";
            this.Text = "RegistroUsuario";
            this.Load += new System.EventHandler(this.frmRegistroUsuario_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tbRegistrarUsuario.ResumeLayout(false);
            this.tbRegistrarUsuario.PerformLayout();
            this.tbActualizarUsuario.ResumeLayout(false);
            this.tbActualizarUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActualizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Button btnIniciarSesion;
        private System.Windows.Forms.TextBox txtNombreUsuario;
        private System.Windows.Forms.Label lblAsignarRol;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbRoles;
        private System.Windows.Forms.TextBox txtContraseña;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tbRegistrarUsuario;
        private System.Windows.Forms.TabPage tbActualizarUsuario;
        private System.Windows.Forms.TextBox txtContrasenaActualizar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtEmailActualizar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNombreActualizar;
        private System.Windows.Forms.ComboBox cbRolActualizar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dgvActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.ErrorProvider errorProvider2;
    }
}