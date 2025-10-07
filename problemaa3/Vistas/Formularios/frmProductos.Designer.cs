namespace Vistas.Formularios
{
    partial class frmProductos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductos));
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.tbActualizarroducto = new System.Windows.Forms.TabPage();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.dgvProductosActualizar = new System.Windows.Forms.DataGridView();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.gbInfoActualizar = new System.Windows.Forms.GroupBox();
            this.cbProveedorActualizar = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPiezasActualizar = new System.Windows.Forms.TextBox();
            this.lblPiezas = new System.Windows.Forms.Label();
            this.txtDescripcionActualizar = new System.Windows.Forms.TextBox();
            this.txtPrecioActualizar = new System.Windows.Forms.TextBox();
            this.txtnombreActualizar = new System.Windows.Forms.TextBox();
            this.lblPrecioActualizar = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblnombreActualizar = new System.Windows.Forms.Label();
            this.tcAgregarProducto = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBuscar1 = new System.Windows.Forms.TextBox();
            this.dgvProductos = new System.Windows.Forms.DataGridView();
            this.btnInsertar = new System.Windows.Forms.Button();
            this.gbInfoProducto = new System.Windows.Forms.GroupBox();
            this.cbProveedor = new System.Windows.Forms.ComboBox();
            this.lblProveedor = new System.Windows.Forms.Label();
            this.txtUnidad = new System.Windows.Forms.TextBox();
            this.lblUnidad = new System.Windows.Forms.Label();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.lblZapato = new System.Windows.Forms.Label();
            this.tcRegistarProducto = new System.Windows.Forms.TabControl();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.tbActualizarroducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosActualizar)).BeginInit();
            this.gbInfoActualizar.SuspendLayout();
            this.tcAgregarProducto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).BeginInit();
            this.gbInfoProducto.SuspendLayout();
            this.tcRegistarProducto.SuspendLayout();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // tbActualizarroducto
            // 
            this.tbActualizarroducto.Controls.Add(this.btnEliminar);
            this.tbActualizarroducto.Controls.Add(this.dgvProductosActualizar);
            this.tbActualizarroducto.Controls.Add(this.btnActualizar);
            this.tbActualizarroducto.Controls.Add(this.lblBuscar);
            this.tbActualizarroducto.Controls.Add(this.txtBuscar);
            this.tbActualizarroducto.Controls.Add(this.gbInfoActualizar);
            this.tbActualizarroducto.Location = new System.Drawing.Point(4, 22);
            this.tbActualizarroducto.Name = "tbActualizarroducto";
            this.tbActualizarroducto.Padding = new System.Windows.Forms.Padding(3);
            this.tbActualizarroducto.Size = new System.Drawing.Size(792, 424);
            this.tbActualizarroducto.TabIndex = 1;
            this.tbActualizarroducto.Text = "Actualizar Producto";
            this.tbActualizarroducto.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(539, 159);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(183, 36);
            this.btnEliminar.TabIndex = 15;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // dgvProductosActualizar
            // 
            this.dgvProductosActualizar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductosActualizar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductosActualizar.Location = new System.Drawing.Point(18, 257);
            this.dgvProductosActualizar.Name = "dgvProductosActualizar";
            this.dgvProductosActualizar.Size = new System.Drawing.Size(697, 137);
            this.dgvProductosActualizar.TabIndex = 14;
            this.dgvProductosActualizar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductosActualizar_CellContentClick);
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(539, 105);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(183, 48);
            this.btnActualizar.TabIndex = 13;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click_1);
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(536, 34);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(40, 13);
            this.lblBuscar.TabIndex = 12;
            this.lblBuscar.Text = "Buscar";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(539, 54);
            this.txtBuscar.Multiline = true;
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(183, 31);
            this.txtBuscar.TabIndex = 10;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // gbInfoActualizar
            // 
            this.gbInfoActualizar.Controls.Add(this.cbProveedorActualizar);
            this.gbInfoActualizar.Controls.Add(this.label1);
            this.gbInfoActualizar.Controls.Add(this.txtPiezasActualizar);
            this.gbInfoActualizar.Controls.Add(this.lblPiezas);
            this.gbInfoActualizar.Controls.Add(this.txtDescripcionActualizar);
            this.gbInfoActualizar.Controls.Add(this.txtPrecioActualizar);
            this.gbInfoActualizar.Controls.Add(this.txtnombreActualizar);
            this.gbInfoActualizar.Controls.Add(this.lblPrecioActualizar);
            this.gbInfoActualizar.Controls.Add(this.label4);
            this.gbInfoActualizar.Controls.Add(this.lblnombreActualizar);
            this.gbInfoActualizar.Location = new System.Drawing.Point(18, 20);
            this.gbInfoActualizar.Name = "gbInfoActualizar";
            this.gbInfoActualizar.Size = new System.Drawing.Size(512, 219);
            this.gbInfoActualizar.TabIndex = 8;
            this.gbInfoActualizar.TabStop = false;
            this.gbInfoActualizar.Text = "Info. Productos";
            // 
            // cbProveedorActualizar
            // 
            this.cbProveedorActualizar.FormattingEnabled = true;
            this.cbProveedorActualizar.Location = new System.Drawing.Point(182, 175);
            this.cbProveedorActualizar.Name = "cbProveedorActualizar";
            this.cbProveedorActualizar.Size = new System.Drawing.Size(297, 21);
            this.cbProveedorActualizar.TabIndex = 27;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 183);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 13);
            this.label1.TabIndex = 26;
            this.label1.Text = "Proveedor";
            // 
            // txtPiezasActualizar
            // 
            this.txtPiezasActualizar.Location = new System.Drawing.Point(182, 96);
            this.txtPiezasActualizar.Name = "txtPiezasActualizar";
            this.txtPiezasActualizar.Size = new System.Drawing.Size(297, 20);
            this.txtPiezasActualizar.TabIndex = 25;
            // 
            // lblPiezas
            // 
            this.lblPiezas.AutoSize = true;
            this.lblPiezas.Location = new System.Drawing.Point(34, 103);
            this.lblPiezas.Name = "lblPiezas";
            this.lblPiezas.Size = new System.Drawing.Size(41, 13);
            this.lblPiezas.TabIndex = 24;
            this.lblPiezas.Text = "Unidad";
            // 
            // txtDescripcionActualizar
            // 
            this.txtDescripcionActualizar.Location = new System.Drawing.Point(182, 134);
            this.txtDescripcionActualizar.Name = "txtDescripcionActualizar";
            this.txtDescripcionActualizar.Size = new System.Drawing.Size(297, 20);
            this.txtDescripcionActualizar.TabIndex = 23;
            // 
            // txtPrecioActualizar
            // 
            this.txtPrecioActualizar.Location = new System.Drawing.Point(182, 56);
            this.txtPrecioActualizar.Name = "txtPrecioActualizar";
            this.txtPrecioActualizar.Size = new System.Drawing.Size(297, 20);
            this.txtPrecioActualizar.TabIndex = 22;
            // 
            // txtnombreActualizar
            // 
            this.txtnombreActualizar.Location = new System.Drawing.Point(182, 19);
            this.txtnombreActualizar.Name = "txtnombreActualizar";
            this.txtnombreActualizar.Size = new System.Drawing.Size(297, 20);
            this.txtnombreActualizar.TabIndex = 21;
            // 
            // lblPrecioActualizar
            // 
            this.lblPrecioActualizar.AutoSize = true;
            this.lblPrecioActualizar.Location = new System.Drawing.Point(34, 63);
            this.lblPrecioActualizar.Name = "lblPrecioActualizar";
            this.lblPrecioActualizar.Size = new System.Drawing.Size(40, 13);
            this.lblPrecioActualizar.TabIndex = 20;
            this.lblPrecioActualizar.Text = "Precio:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 141);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 13);
            this.label4.TabIndex = 19;
            this.label4.Text = "Descripcion:";
            // 
            // lblnombreActualizar
            // 
            this.lblnombreActualizar.AutoSize = true;
            this.lblnombreActualizar.Location = new System.Drawing.Point(34, 26);
            this.lblnombreActualizar.Name = "lblnombreActualizar";
            this.lblnombreActualizar.Size = new System.Drawing.Size(110, 13);
            this.lblnombreActualizar.TabIndex = 18;
            this.lblnombreActualizar.Text = "Nombre del Producto:";
            // 
            // tcAgregarProducto
            // 
            this.tcAgregarProducto.Controls.Add(this.label2);
            this.tcAgregarProducto.Controls.Add(this.txtBuscar1);
            this.tcAgregarProducto.Controls.Add(this.dgvProductos);
            this.tcAgregarProducto.Controls.Add(this.btnInsertar);
            this.tcAgregarProducto.Controls.Add(this.gbInfoProducto);
            this.tcAgregarProducto.Location = new System.Drawing.Point(4, 22);
            this.tcAgregarProducto.Name = "tcAgregarProducto";
            this.tcAgregarProducto.Padding = new System.Windows.Forms.Padding(3);
            this.tcAgregarProducto.Size = new System.Drawing.Size(792, 424);
            this.tcAgregarProducto.TabIndex = 0;
            this.tcAgregarProducto.Text = "Agregar Producto";
            this.tcAgregarProducto.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(486, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(40, 13);
            this.label2.TabIndex = 15;
            this.label2.Text = "Buscar";
            // 
            // txtBuscar1
            // 
            this.txtBuscar1.Location = new System.Drawing.Point(489, 60);
            this.txtBuscar1.Multiline = true;
            this.txtBuscar1.Name = "txtBuscar1";
            this.txtBuscar1.Size = new System.Drawing.Size(233, 31);
            this.txtBuscar1.TabIndex = 13;
            this.txtBuscar1.TextChanged += new System.EventHandler(this.txtBuscar1_TextChanged);
            // 
            // dgvProductos
            // 
            this.dgvProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProductos.Location = new System.Drawing.Point(19, 261);
            this.dgvProductos.Name = "dgvProductos";
            this.dgvProductos.Size = new System.Drawing.Size(703, 133);
            this.dgvProductos.TabIndex = 12;
            this.dgvProductos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellContentClick);
            // 
            // btnInsertar
            // 
            this.btnInsertar.Location = new System.Drawing.Point(489, 101);
            this.btnInsertar.Name = "btnInsertar";
            this.btnInsertar.Size = new System.Drawing.Size(233, 64);
            this.btnInsertar.TabIndex = 11;
            this.btnInsertar.Text = "Insertar";
            this.btnInsertar.UseVisualStyleBackColor = true;
            this.btnInsertar.Click += new System.EventHandler(this.btnInsertar_Click);
            // 
            // gbInfoProducto
            // 
            this.gbInfoProducto.Controls.Add(this.cbProveedor);
            this.gbInfoProducto.Controls.Add(this.lblProveedor);
            this.gbInfoProducto.Controls.Add(this.txtUnidad);
            this.gbInfoProducto.Controls.Add(this.lblUnidad);
            this.gbInfoProducto.Controls.Add(this.txtDescripcion);
            this.gbInfoProducto.Controls.Add(this.txtPrecio);
            this.gbInfoProducto.Controls.Add(this.txtnombre);
            this.gbInfoProducto.Controls.Add(this.lblPrecio);
            this.gbInfoProducto.Controls.Add(this.lblDescripcion);
            this.gbInfoProducto.Controls.Add(this.lblZapato);
            this.gbInfoProducto.Location = new System.Drawing.Point(19, 17);
            this.gbInfoProducto.Name = "gbInfoProducto";
            this.gbInfoProducto.Size = new System.Drawing.Size(464, 231);
            this.gbInfoProducto.TabIndex = 1;
            this.gbInfoProducto.TabStop = false;
            this.gbInfoProducto.Text = "Info. Producto";
            // 
            // cbProveedor
            // 
            this.cbProveedor.FormattingEnabled = true;
            this.cbProveedor.Location = new System.Drawing.Point(154, 182);
            this.cbProveedor.Name = "cbProveedor";
            this.cbProveedor.Size = new System.Drawing.Size(297, 21);
            this.cbProveedor.TabIndex = 17;
            // 
            // lblProveedor
            // 
            this.lblProveedor.AutoSize = true;
            this.lblProveedor.Location = new System.Drawing.Point(6, 190);
            this.lblProveedor.Name = "lblProveedor";
            this.lblProveedor.Size = new System.Drawing.Size(56, 13);
            this.lblProveedor.TabIndex = 16;
            this.lblProveedor.Text = "Proveedor";
            // 
            // txtUnidad
            // 
            this.txtUnidad.Location = new System.Drawing.Point(154, 103);
            this.txtUnidad.Name = "txtUnidad";
            this.txtUnidad.Size = new System.Drawing.Size(297, 20);
            this.txtUnidad.TabIndex = 15;
            // 
            // lblUnidad
            // 
            this.lblUnidad.AutoSize = true;
            this.lblUnidad.Location = new System.Drawing.Point(6, 110);
            this.lblUnidad.Name = "lblUnidad";
            this.lblUnidad.Size = new System.Drawing.Size(41, 13);
            this.lblUnidad.TabIndex = 14;
            this.lblUnidad.Text = "Unidad";
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Location = new System.Drawing.Point(154, 141);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(297, 20);
            this.txtDescripcion.TabIndex = 13;
            // 
            // txtPrecio
            // 
            this.txtPrecio.Location = new System.Drawing.Point(154, 63);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(297, 20);
            this.txtPrecio.TabIndex = 10;
            // 
            // txtnombre
            // 
            this.txtnombre.Location = new System.Drawing.Point(154, 26);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(297, 20);
            this.txtnombre.TabIndex = 9;
            // 
            // lblPrecio
            // 
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(6, 70);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.Size = new System.Drawing.Size(40, 13);
            this.lblPrecio.TabIndex = 8;
            this.lblPrecio.Text = "Precio:";
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(6, 148);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(66, 13);
            this.lblDescripcion.TabIndex = 6;
            this.lblDescripcion.Text = "Descripcion:";
            // 
            // lblZapato
            // 
            this.lblZapato.AutoSize = true;
            this.lblZapato.Location = new System.Drawing.Point(6, 33);
            this.lblZapato.Name = "lblZapato";
            this.lblZapato.Size = new System.Drawing.Size(110, 13);
            this.lblZapato.TabIndex = 5;
            this.lblZapato.Text = "Nombre del Producto:";
            // 
            // tcRegistarProducto
            // 
            this.tcRegistarProducto.Controls.Add(this.tcAgregarProducto);
            this.tcRegistarProducto.Controls.Add(this.tbActualizarroducto);
            this.tcRegistarProducto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcRegistarProducto.Location = new System.Drawing.Point(0, 0);
            this.tcRegistarProducto.Name = "tcRegistarProducto";
            this.tcRegistarProducto.SelectedIndex = 0;
            this.tcRegistarProducto.Size = new System.Drawing.Size(800, 450);
            this.tcRegistarProducto.TabIndex = 0;
            // 
            // frmProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tcRegistarProducto);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmProductos";
            this.Text = "frmProductos";
            this.Load += new System.EventHandler(this.frmProductos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.tbActualizarroducto.ResumeLayout(false);
            this.tbActualizarroducto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductosActualizar)).EndInit();
            this.gbInfoActualizar.ResumeLayout(false);
            this.gbInfoActualizar.PerformLayout();
            this.tcAgregarProducto.ResumeLayout(false);
            this.tcAgregarProducto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductos)).EndInit();
            this.gbInfoProducto.ResumeLayout(false);
            this.gbInfoProducto.PerformLayout();
            this.tcRegistarProducto.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TabControl tcRegistarProducto;
        private System.Windows.Forms.TabPage tcAgregarProducto;
        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.Button btnInsertar;
        private System.Windows.Forms.GroupBox gbInfoProducto;
        private System.Windows.Forms.ComboBox cbProveedor;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.TextBox txtUnidad;
        private System.Windows.Forms.Label lblUnidad;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblZapato;
        private System.Windows.Forms.TabPage tbActualizarroducto;
        private System.Windows.Forms.DataGridView dgvProductosActualizar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.GroupBox gbInfoActualizar;
        private System.Windows.Forms.ComboBox cbProveedorActualizar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtPiezasActualizar;
        private System.Windows.Forms.Label lblPiezas;
        private System.Windows.Forms.TextBox txtDescripcionActualizar;
        private System.Windows.Forms.TextBox txtPrecioActualizar;
        private System.Windows.Forms.TextBox txtnombreActualizar;
        private System.Windows.Forms.Label lblPrecioActualizar;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblnombreActualizar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBuscar1;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
    }
}