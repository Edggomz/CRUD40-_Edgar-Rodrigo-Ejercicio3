namespace Vistas.Formularios
{
    partial class frmProvedores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProvedores));
            this.tcRegistarProveedor = new System.Windows.Forms.TabControl();
            this.tcAgregarProducto = new System.Windows.Forms.TabPage();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.txtBuscar1 = new System.Windows.Forms.TextBox();
            this.dgvProveedoresAgregar = new System.Windows.Forms.DataGridView();
            this.gbInfoProducto = new System.Windows.Forms.GroupBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblNumero = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtDireccionProveedor = new System.Windows.Forms.TextBox();
            this.txtEmailProvedor = new System.Windows.Forms.TextBox();
            this.txtNumeroProveedor = new System.Windows.Forms.TextBox();
            this.txtnombre_Proveedor = new System.Windows.Forms.TextBox();
            this.tbActualizarroducto = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtDireccionActualizar = new System.Windows.Forms.TextBox();
            this.txtEmailActualizar = new System.Windows.Forms.TextBox();
            this.txtNumeroActualizar = new System.Windows.Forms.TextBox();
            this.txtNombreActualizar = new System.Windows.Forms.TextBox();
            this.dgvProveedoresActualizar = new System.Windows.Forms.DataGridView();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tcRegistarProveedor.SuspendLayout();
            this.tcAgregarProducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProveedoresAgregar)).BeginInit();
            this.gbInfoProducto.SuspendLayout();
            this.tbActualizarroducto.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProveedoresActualizar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tcRegistarProveedor
            // 
            this.tcRegistarProveedor.Controls.Add(this.tcAgregarProducto);
            this.tcRegistarProveedor.Controls.Add(this.tbActualizarroducto);
            this.tcRegistarProveedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcRegistarProveedor.Location = new System.Drawing.Point(0, 0);
            this.tcRegistarProveedor.Name = "tcRegistarProveedor";
            this.tcRegistarProveedor.SelectedIndex = 0;
            this.tcRegistarProveedor.Size = new System.Drawing.Size(800, 450);
            this.tcRegistarProveedor.TabIndex = 2;
            // 
            // tcAgregarProducto
            // 
            this.tcAgregarProducto.Controls.Add(this.btnAgregar);
            this.tcAgregarProducto.Controls.Add(this.label7);
            this.tcAgregarProducto.Controls.Add(this.txtBuscar1);
            this.tcAgregarProducto.Controls.Add(this.dgvProveedoresAgregar);
            this.tcAgregarProducto.Controls.Add(this.gbInfoProducto);
            this.tcAgregarProducto.Location = new System.Drawing.Point(4, 22);
            this.tcAgregarProducto.Name = "tcAgregarProducto";
            this.tcAgregarProducto.Padding = new System.Windows.Forms.Padding(3);
            this.tcAgregarProducto.Size = new System.Drawing.Size(792, 424);
            this.tcAgregarProducto.TabIndex = 0;
            this.tcAgregarProducto.Text = "Agregar Proveedor";
            this.tcAgregarProducto.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(498, 103);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(224, 43);
            this.btnAgregar.TabIndex = 15;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(495, 41);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(40, 13);
            this.label7.TabIndex = 14;
            this.label7.Text = "Buscar";
            // 
            // txtBuscar1
            // 
            this.txtBuscar1.Location = new System.Drawing.Point(498, 57);
            this.txtBuscar1.Multiline = true;
            this.txtBuscar1.Name = "txtBuscar1";
            this.txtBuscar1.Size = new System.Drawing.Size(224, 33);
            this.txtBuscar1.TabIndex = 13;
            this.txtBuscar1.TextChanged += new System.EventHandler(this.txtBuscar1_TextChanged);
            // 
            // dgvProveedoresAgregar
            // 
            this.dgvProveedoresAgregar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProveedoresAgregar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProveedoresAgregar.Location = new System.Drawing.Point(19, 186);
            this.dgvProveedoresAgregar.Name = "dgvProveedoresAgregar";
            this.dgvProveedoresAgregar.Size = new System.Drawing.Size(703, 208);
            this.dgvProveedoresAgregar.TabIndex = 12;
            this.dgvProveedoresAgregar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProveedoresAgregar_CellContentClick);
            // 
            // gbInfoProducto
            // 
            this.gbInfoProducto.Controls.Add(this.lblEmail);
            this.gbInfoProducto.Controls.Add(this.label3);
            this.gbInfoProducto.Controls.Add(this.lblNumero);
            this.gbInfoProducto.Controls.Add(this.lblNombre);
            this.gbInfoProducto.Controls.Add(this.txtDireccionProveedor);
            this.gbInfoProducto.Controls.Add(this.txtEmailProvedor);
            this.gbInfoProducto.Controls.Add(this.txtNumeroProveedor);
            this.gbInfoProducto.Controls.Add(this.txtnombre_Proveedor);
            this.gbInfoProducto.Location = new System.Drawing.Point(19, 28);
            this.gbInfoProducto.Name = "gbInfoProducto";
            this.gbInfoProducto.Size = new System.Drawing.Size(464, 134);
            this.gbInfoProducto.TabIndex = 1;
            this.gbInfoProducto.TabStop = false;
            this.gbInfoProducto.Text = "Info. Proveedor";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(239, 29);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(95, 13);
            this.lblEmail.TabIndex = 16;
            this.lblEmail.Text = "Email del Provedor";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(239, 62);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 13);
            this.label3.TabIndex = 15;
            this.label3.Text = "Direccion";
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Location = new System.Drawing.Point(6, 89);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(113, 13);
            this.lblNumero.TabIndex = 14;
            this.lblNumero.Text = "Numero del Proveedor";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(6, 29);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(113, 13);
            this.lblNombre.TabIndex = 13;
            this.lblNombre.Text = "Nombre del Proveedor";
            // 
            // txtDireccionProveedor
            // 
            this.txtDireccionProveedor.Location = new System.Drawing.Point(242, 89);
            this.txtDireccionProveedor.Name = "txtDireccionProveedor";
            this.txtDireccionProveedor.Size = new System.Drawing.Size(212, 20);
            this.txtDireccionProveedor.TabIndex = 12;
            // 
            // txtEmailProvedor
            // 
            this.txtEmailProvedor.Location = new System.Drawing.Point(354, 29);
            this.txtEmailProvedor.Name = "txtEmailProvedor";
            this.txtEmailProvedor.Size = new System.Drawing.Size(100, 20);
            this.txtEmailProvedor.TabIndex = 11;
            // 
            // txtNumeroProveedor
            // 
            this.txtNumeroProveedor.Location = new System.Drawing.Point(125, 89);
            this.txtNumeroProveedor.Name = "txtNumeroProveedor";
            this.txtNumeroProveedor.Size = new System.Drawing.Size(100, 20);
            this.txtNumeroProveedor.TabIndex = 10;
            this.txtNumeroProveedor.TextChanged += new System.EventHandler(this.txtNumeroProveedor_TextChanged);
            // 
            // txtnombre_Proveedor
            // 
            this.txtnombre_Proveedor.Location = new System.Drawing.Point(125, 29);
            this.txtnombre_Proveedor.Name = "txtnombre_Proveedor";
            this.txtnombre_Proveedor.Size = new System.Drawing.Size(100, 20);
            this.txtnombre_Proveedor.TabIndex = 9;
            this.txtnombre_Proveedor.TextChanged += new System.EventHandler(this.txtnombre_Proveedor_TextChanged);
            // 
            // tbActualizarroducto
            // 
            this.tbActualizarroducto.Controls.Add(this.label1);
            this.tbActualizarroducto.Controls.Add(this.txtBuscar);
            this.tbActualizarroducto.Controls.Add(this.btnActualizar);
            this.tbActualizarroducto.Controls.Add(this.btnEliminar);
            this.tbActualizarroducto.Controls.Add(this.groupBox1);
            this.tbActualizarroducto.Controls.Add(this.dgvProveedoresActualizar);
            this.tbActualizarroducto.Location = new System.Drawing.Point(4, 22);
            this.tbActualizarroducto.Name = "tbActualizarroducto";
            this.tbActualizarroducto.Padding = new System.Windows.Forms.Padding(3);
            this.tbActualizarroducto.Size = new System.Drawing.Size(792, 424);
            this.tbActualizarroducto.TabIndex = 1;
            this.tbActualizarroducto.Text = "Actualizar Proveedor";
            this.tbActualizarroducto.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(485, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 13);
            this.label1.TabIndex = 19;
            this.label1.Text = "Buscar";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(488, 47);
            this.txtBuscar.Multiline = true;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(233, 26);
            this.txtBuscar.TabIndex = 18;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(488, 79);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(233, 36);
            this.btnActualizar.TabIndex = 17;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(488, 118);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(233, 40);
            this.btnEliminar.TabIndex = 16;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtDireccionActualizar);
            this.groupBox1.Controls.Add(this.txtEmailActualizar);
            this.groupBox1.Controls.Add(this.txtNumeroActualizar);
            this.groupBox1.Controls.Add(this.txtNombreActualizar);
            this.groupBox1.Location = new System.Drawing.Point(18, 29);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(464, 134);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Info. Proveedor";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(239, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 13);
            this.label2.TabIndex = 16;
            this.label2.Text = "Email del Provedor";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(239, 62);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Direccion";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 89);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(113, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "Numero del Proveedor";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 29);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Nombre del Proveedor";
            // 
            // txtDireccionActualizar
            // 
            this.txtDireccionActualizar.Location = new System.Drawing.Point(242, 89);
            this.txtDireccionActualizar.Name = "txtDireccionActualizar";
            this.txtDireccionActualizar.Size = new System.Drawing.Size(212, 20);
            this.txtDireccionActualizar.TabIndex = 12;
            // 
            // txtEmailActualizar
            // 
            this.txtEmailActualizar.Location = new System.Drawing.Point(354, 29);
            this.txtEmailActualizar.Name = "txtEmailActualizar";
            this.txtEmailActualizar.Size = new System.Drawing.Size(100, 20);
            this.txtEmailActualizar.TabIndex = 11;
            // 
            // txtNumeroActualizar
            // 
            this.txtNumeroActualizar.Location = new System.Drawing.Point(125, 89);
            this.txtNumeroActualizar.Name = "txtNumeroActualizar";
            this.txtNumeroActualizar.Size = new System.Drawing.Size(100, 20);
            this.txtNumeroActualizar.TabIndex = 10;
            // 
            // txtNombreActualizar
            // 
            this.txtNombreActualizar.Location = new System.Drawing.Point(125, 29);
            this.txtNombreActualizar.Name = "txtNombreActualizar";
            this.txtNombreActualizar.Size = new System.Drawing.Size(100, 20);
            this.txtNombreActualizar.TabIndex = 9;
            // 
            // dgvProveedoresActualizar
            // 
            this.dgvProveedoresActualizar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProveedoresActualizar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProveedoresActualizar.Location = new System.Drawing.Point(18, 199);
            this.dgvProveedoresActualizar.Name = "dgvProveedoresActualizar";
            this.dgvProveedoresActualizar.Size = new System.Drawing.Size(697, 195);
            this.dgvProveedoresActualizar.TabIndex = 14;
            this.dgvProveedoresActualizar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProveedoresActualizar_CellContentClick);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // frmProvedores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tcRegistarProveedor);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmProvedores";
            this.Text = "Provedores";
            this.Load += new System.EventHandler(this.frmProvedores_Load);
            this.tcRegistarProveedor.ResumeLayout(false);
            this.tcAgregarProducto.ResumeLayout(false);
            this.tcAgregarProducto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProveedoresAgregar)).EndInit();
            this.gbInfoProducto.ResumeLayout(false);
            this.gbInfoProducto.PerformLayout();
            this.tbActualizarroducto.ResumeLayout(false);
            this.tbActualizarroducto.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProveedoresActualizar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tcRegistarProveedor;
        private System.Windows.Forms.TabPage tcAgregarProducto;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtBuscar1;
        private System.Windows.Forms.DataGridView dgvProveedoresAgregar;
        private System.Windows.Forms.GroupBox gbInfoProducto;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtDireccionProveedor;
        private System.Windows.Forms.TextBox txtEmailProvedor;
        private System.Windows.Forms.TextBox txtNumeroProveedor;
        private System.Windows.Forms.TextBox txtnombre_Proveedor;
        private System.Windows.Forms.TabPage tbActualizarroducto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtDireccionActualizar;
        private System.Windows.Forms.TextBox txtEmailActualizar;
        private System.Windows.Forms.TextBox txtNumeroActualizar;
        private System.Windows.Forms.TextBox txtNombreActualizar;
        private System.Windows.Forms.DataGridView dgvProveedoresActualizar;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}