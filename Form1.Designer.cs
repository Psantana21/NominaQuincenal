namespace NominaQuincenal
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpEmpleado = new System.Windows.Forms.GroupBox();
            this.grpPago = new System.Windows.Forms.GroupBox();
            this.grpNomina = new System.Windows.Forms.GroupBox();
            this.grpResumen = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblContrato = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.rdbFijo = new System.Windows.Forms.RadioButton();
            this.rdbTemporal = new System.Windows.Forms.RadioButton();
            this.cmbCargo = new System.Windows.Forms.ComboBox();
            this.lblCargo = new System.Windows.Forms.Label();
            this.lblHoras = new System.Windows.Forms.Label();
            this.txtHoras = new System.Windows.Forms.TextBox();
            this.chkTransporte = new System.Windows.Forms.CheckBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.lstNomina = new System.Windows.Forms.ListBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.lblTotalEmpleados = new System.Windows.Forms.Label();
            this.lblBruto = new System.Windows.Forms.Label();
            this.lblTotalBruto = new System.Windows.Forms.Label();
            this.lblDeducciones = new System.Windows.Forms.Label();
            this.lblTotalDeducciones = new System.Windows.Forms.Label();
            this.lblNeto = new System.Windows.Forms.Label();
            this.lblTotalNeto = new System.Windows.Forms.Label();
            this.btnResumen = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.grpEmpleado.SuspendLayout();
            this.grpPago.SuspendLayout();
            this.grpNomina.SuspendLayout();
            this.grpResumen.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpEmpleado
            // 
            this.grpEmpleado.Controls.Add(this.rdbTemporal);
            this.grpEmpleado.Controls.Add(this.rdbFijo);
            this.grpEmpleado.Controls.Add(this.txtNombre);
            this.grpEmpleado.Controls.Add(this.lblContrato);
            this.grpEmpleado.Controls.Add(this.lblNombre);
            this.grpEmpleado.Location = new System.Drawing.Point(13, 12);
            this.grpEmpleado.Name = "grpEmpleado";
            this.grpEmpleado.Size = new System.Drawing.Size(320, 131);
            this.grpEmpleado.TabIndex = 0;
            this.grpEmpleado.TabStop = false;
            this.grpEmpleado.Text = "Datos del Empleado";
            // 
            // grpPago
            // 
            this.grpPago.Controls.Add(this.btnRegistrar);
            this.grpPago.Controls.Add(this.chkTransporte);
            this.grpPago.Controls.Add(this.txtHoras);
            this.grpPago.Controls.Add(this.lblHoras);
            this.grpPago.Controls.Add(this.cmbCargo);
            this.grpPago.Controls.Add(this.lblCargo);
            this.grpPago.Location = new System.Drawing.Point(12, 149);
            this.grpPago.Name = "grpPago";
            this.grpPago.Size = new System.Drawing.Size(320, 286);
            this.grpPago.TabIndex = 1;
            this.grpPago.TabStop = false;
            this.grpPago.Text = "Registro de Pago";
            // 
            // grpNomina
            // 
            this.grpNomina.Controls.Add(this.lstNomina);
            this.grpNomina.Location = new System.Drawing.Point(345, 12);
            this.grpNomina.Name = "grpNomina";
            this.grpNomina.Size = new System.Drawing.Size(530, 260);
            this.grpNomina.TabIndex = 1;
            this.grpNomina.TabStop = false;
            this.grpNomina.Text = "Nómina Registrada";
            // 
            // grpResumen
            // 
            this.grpResumen.Controls.Add(this.lblTotalNeto);
            this.grpResumen.Controls.Add(this.lblNeto);
            this.grpResumen.Controls.Add(this.lblTotalDeducciones);
            this.grpResumen.Controls.Add(this.lblDeducciones);
            this.grpResumen.Controls.Add(this.lblTotalBruto);
            this.grpResumen.Controls.Add(this.lblBruto);
            this.grpResumen.Controls.Add(this.lblTotalEmpleados);
            this.grpResumen.Controls.Add(this.lblCantidad);
            this.grpResumen.Location = new System.Drawing.Point(345, 285);
            this.grpResumen.Name = "grpResumen";
            this.grpResumen.Size = new System.Drawing.Size(530, 150);
            this.grpResumen.TabIndex = 2;
            this.grpResumen.TabStop = false;
            this.grpResumen.Text = "Resumen";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(6, 42);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(47, 13);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            // 
            // lblContrato
            // 
            this.lblContrato.AutoSize = true;
            this.lblContrato.Location = new System.Drawing.Point(6, 82);
            this.lblContrato.Name = "lblContrato";
            this.lblContrato.Size = new System.Drawing.Size(89, 13);
            this.lblContrato.TabIndex = 1;
            this.lblContrato.Text = "Tipo de Contrato:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(59, 39);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(240, 20);
            this.txtNombre.TabIndex = 3;
            // 
            // rdbFijo
            // 
            this.rdbFijo.AutoSize = true;
            this.rdbFijo.Location = new System.Drawing.Point(101, 80);
            this.rdbFijo.Name = "rdbFijo";
            this.rdbFijo.Size = new System.Drawing.Size(41, 17);
            this.rdbFijo.TabIndex = 4;
            this.rdbFijo.TabStop = true;
            this.rdbFijo.Text = "Fijo";
            this.rdbFijo.UseVisualStyleBackColor = true;
            // 
            // rdbTemporal
            // 
            this.rdbTemporal.AutoSize = true;
            this.rdbTemporal.Location = new System.Drawing.Point(160, 80);
            this.rdbTemporal.Name = "rdbTemporal";
            this.rdbTemporal.Size = new System.Drawing.Size(69, 17);
            this.rdbTemporal.TabIndex = 5;
            this.rdbTemporal.TabStop = true;
            this.rdbTemporal.Text = "Temporal";
            this.rdbTemporal.UseVisualStyleBackColor = true;
            // 
            // cmbCargo
            // 
            this.cmbCargo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCargo.FormattingEnabled = true;
            this.cmbCargo.Items.AddRange(new object[] {
            "Auxiliar",
            "Técnico",
            "",
            "Supervisor",
            "",
            "Gerente"});
            this.cmbCargo.Location = new System.Drawing.Point(59, 28);
            this.cmbCargo.Name = "cmbCargo";
            this.cmbCargo.Size = new System.Drawing.Size(240, 21);
            this.cmbCargo.TabIndex = 8;
            // 
            // lblCargo
            // 
            this.lblCargo.AutoSize = true;
            this.lblCargo.Location = new System.Drawing.Point(15, 31);
            this.lblCargo.Name = "lblCargo";
            this.lblCargo.Size = new System.Drawing.Size(38, 13);
            this.lblCargo.TabIndex = 7;
            this.lblCargo.Text = "Cargo:";
            // 
            // lblHoras
            // 
            this.lblHoras.AutoSize = true;
            this.lblHoras.Location = new System.Drawing.Point(15, 71);
            this.lblHoras.Name = "lblHoras";
            this.lblHoras.Size = new System.Drawing.Size(169, 13);
            this.lblHoras.TabIndex = 9;
            this.lblHoras.Text = "Horas Trabajadas en la Quincena:";
            // 
            // txtHoras
            // 
            this.txtHoras.Location = new System.Drawing.Point(18, 96);
            this.txtHoras.Name = "txtHoras";
            this.txtHoras.Size = new System.Drawing.Size(124, 20);
            this.txtHoras.TabIndex = 10;
            // 
            // chkTransporte
            // 
            this.chkTransporte.AutoSize = true;
            this.chkTransporte.Location = new System.Drawing.Point(18, 137);
            this.chkTransporte.Name = "chkTransporte";
            this.chkTransporte.Size = new System.Drawing.Size(139, 17);
            this.chkTransporte.TabIndex = 11;
            this.chkTransporte.Text = "Incentivo de Transporte";
            this.chkTransporte.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(19, 214);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(280, 35);
            this.btnRegistrar.TabIndex = 12;
            this.btnRegistrar.Text = "Registrar Empleado";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // lstNomina
            // 
            this.lstNomina.FormattingEnabled = true;
            this.lstNomina.HorizontalScrollbar = true;
            this.lstNomina.Location = new System.Drawing.Point(15, 19);
            this.lstNomina.Name = "lstNomina";
            this.lstNomina.Size = new System.Drawing.Size(500, 212);
            this.lstNomina.TabIndex = 0;
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(12, 26);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(122, 13);
            this.lblCantidad.TabIndex = 0;
            this.lblCantidad.Text = "Cantidad de Empleados:";
            // 
            // lblTotalEmpleados
            // 
            this.lblTotalEmpleados.AutoSize = true;
            this.lblTotalEmpleados.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalEmpleados.Location = new System.Drawing.Point(406, 26);
            this.lblTotalEmpleados.Name = "lblTotalEmpleados";
            this.lblTotalEmpleados.Size = new System.Drawing.Size(14, 13);
            this.lblTotalEmpleados.TabIndex = 1;
            this.lblTotalEmpleados.Text = "0";
            // 
            // lblBruto
            // 
            this.lblBruto.AutoSize = true;
            this.lblBruto.Location = new System.Drawing.Point(12, 63);
            this.lblBruto.Name = "lblBruto";
            this.lblBruto.Size = new System.Drawing.Size(62, 13);
            this.lblBruto.TabIndex = 2;
            this.lblBruto.Text = "Total Bruto:";
            // 
            // lblTotalBruto
            // 
            this.lblTotalBruto.AutoSize = true;
            this.lblTotalBruto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalBruto.Location = new System.Drawing.Point(384, 63);
            this.lblTotalBruto.Name = "lblTotalBruto";
            this.lblTotalBruto.Size = new System.Drawing.Size(61, 13);
            this.lblTotalBruto.TabIndex = 3;
            this.lblTotalBruto.Text = "RD$ 0.00";
            // 
            // lblDeducciones
            // 
            this.lblDeducciones.AutoSize = true;
            this.lblDeducciones.Location = new System.Drawing.Point(12, 89);
            this.lblDeducciones.Name = "lblDeducciones";
            this.lblDeducciones.Size = new System.Drawing.Size(100, 13);
            this.lblDeducciones.TabIndex = 4;
            this.lblDeducciones.Text = "Total Deducciones:";
            // 
            // lblTotalDeducciones
            // 
            this.lblTotalDeducciones.AutoSize = true;
            this.lblTotalDeducciones.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDeducciones.Location = new System.Drawing.Point(384, 89);
            this.lblTotalDeducciones.Name = "lblTotalDeducciones";
            this.lblTotalDeducciones.Size = new System.Drawing.Size(61, 13);
            this.lblTotalDeducciones.TabIndex = 5;
            this.lblTotalDeducciones.Text = "RD$ 0.00";
            // 
            // lblNeto
            // 
            this.lblNeto.AutoSize = true;
            this.lblNeto.Location = new System.Drawing.Point(12, 112);
            this.lblNeto.Name = "lblNeto";
            this.lblNeto.Size = new System.Drawing.Size(60, 13);
            this.lblNeto.TabIndex = 6;
            this.lblNeto.Text = "Total Neto:";
            // 
            // lblTotalNeto
            // 
            this.lblTotalNeto.AutoSize = true;
            this.lblTotalNeto.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalNeto.Location = new System.Drawing.Point(384, 112);
            this.lblTotalNeto.Name = "lblTotalNeto";
            this.lblTotalNeto.Size = new System.Drawing.Size(61, 13);
            this.lblTotalNeto.TabIndex = 7;
            this.lblTotalNeto.Text = "RD$ 0.00";
            // 
            // btnResumen
            // 
            this.btnResumen.Location = new System.Drawing.Point(12, 457);
            this.btnResumen.Name = "btnResumen";
            this.btnResumen.Size = new System.Drawing.Size(172, 32);
            this.btnResumen.TabIndex = 3;
            this.btnResumen.Text = "Mostrar Resumen";
            this.btnResumen.UseVisualStyleBackColor = true;
            this.btnResumen.Click += new System.EventHandler(this.btnResumen_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(703, 457);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(172, 32);
            this.btnSalir.TabIndex = 6;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(361, 457);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(172, 32);
            this.btnLimpiar.TabIndex = 7;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 511);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnResumen);
            this.Controls.Add(this.grpResumen);
            this.Controls.Add(this.grpPago);
            this.Controls.Add(this.grpNomina);
            this.Controls.Add(this.grpEmpleado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nómina Quincenal";
            this.grpEmpleado.ResumeLayout(false);
            this.grpEmpleado.PerformLayout();
            this.grpPago.ResumeLayout(false);
            this.grpPago.PerformLayout();
            this.grpNomina.ResumeLayout(false);
            this.grpResumen.ResumeLayout(false);
            this.grpResumen.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpEmpleado;
        private System.Windows.Forms.GroupBox grpPago;
        private System.Windows.Forms.GroupBox grpNomina;
        private System.Windows.Forms.Label lblContrato;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.GroupBox grpResumen;
        private System.Windows.Forms.RadioButton rdbTemporal;
        private System.Windows.Forms.RadioButton rdbFijo;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.CheckBox chkTransporte;
        private System.Windows.Forms.TextBox txtHoras;
        private System.Windows.Forms.Label lblHoras;
        private System.Windows.Forms.ComboBox cmbCargo;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.ListBox lstNomina;
        private System.Windows.Forms.Label lblTotalNeto;
        private System.Windows.Forms.Label lblNeto;
        private System.Windows.Forms.Label lblTotalDeducciones;
        private System.Windows.Forms.Label lblDeducciones;
        private System.Windows.Forms.Label lblTotalBruto;
        private System.Windows.Forms.Label lblBruto;
        private System.Windows.Forms.Label lblTotalEmpleados;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Button btnResumen;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnLimpiar;
    }
}

