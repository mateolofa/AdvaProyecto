namespace AdvaProyecto
{
    partial class frmInicio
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.sistemaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.acecaDeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.salirToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.empleadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaDeEmpleadosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.darDeAltaUnEmpleadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.darDeBajaUnEmpleadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.modificarUnEmpleadoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.consultaDeStockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem2 = new System.Windows.Forms.ToolStripSeparator();
            this.ventaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sistemaToolStripMenuItem,
            this.empleadosToolStripMenuItem,
            this.productosToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // sistemaToolStripMenuItem
            // 
            this.sistemaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.acecaDeToolStripMenuItem,
            this.toolStripMenuItem1,
            this.salirToolStripMenuItem});
            this.sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            this.sistemaToolStripMenuItem.Size = new System.Drawing.Size(60, 20);
            this.sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // acecaDeToolStripMenuItem
            // 
            this.acecaDeToolStripMenuItem.Name = "acecaDeToolStripMenuItem";
            this.acecaDeToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.acecaDeToolStripMenuItem.Text = "Aceca de...";
            this.acecaDeToolStripMenuItem.Click += new System.EventHandler(this.acecaDeToolStripMenuItem_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(128, 6);
            // 
            // salirToolStripMenuItem
            // 
            this.salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            this.salirToolStripMenuItem.Size = new System.Drawing.Size(131, 22);
            this.salirToolStripMenuItem.Text = "Salir";
            this.salirToolStripMenuItem.Click += new System.EventHandler(this.salirToolStripMenuItem_Click);
            // 
            // empleadosToolStripMenuItem
            // 
            this.empleadosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.consultaDeEmpleadosToolStripMenuItem,
            this.darDeAltaUnEmpleadoToolStripMenuItem,
            this.darDeBajaUnEmpleadoToolStripMenuItem,
            this.modificarUnEmpleadoToolStripMenuItem});
            this.empleadosToolStripMenuItem.Name = "empleadosToolStripMenuItem";
            this.empleadosToolStripMenuItem.Size = new System.Drawing.Size(77, 20);
            this.empleadosToolStripMenuItem.Text = "Empleados";
            // 
            // consultaDeEmpleadosToolStripMenuItem
            // 
            this.consultaDeEmpleadosToolStripMenuItem.Name = "consultaDeEmpleadosToolStripMenuItem";
            this.consultaDeEmpleadosToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.consultaDeEmpleadosToolStripMenuItem.Text = "Consulta de empleados...";
            this.consultaDeEmpleadosToolStripMenuItem.Click += new System.EventHandler(this.consultaDeEmpleadosToolStripMenuItem_Click);
            // 
            // darDeAltaUnEmpleadoToolStripMenuItem
            // 
            this.darDeAltaUnEmpleadoToolStripMenuItem.Name = "darDeAltaUnEmpleadoToolStripMenuItem";
            this.darDeAltaUnEmpleadoToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.darDeAltaUnEmpleadoToolStripMenuItem.Text = "Dar de alta un empleado...";
            this.darDeAltaUnEmpleadoToolStripMenuItem.Click += new System.EventHandler(this.darDeAltaUnEmpleadoToolStripMenuItem_Click);
            // 
            // darDeBajaUnEmpleadoToolStripMenuItem
            // 
            this.darDeBajaUnEmpleadoToolStripMenuItem.Name = "darDeBajaUnEmpleadoToolStripMenuItem";
            this.darDeBajaUnEmpleadoToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.darDeBajaUnEmpleadoToolStripMenuItem.Text = "Dar de baja un empleado...";
            this.darDeBajaUnEmpleadoToolStripMenuItem.Click += new System.EventHandler(this.darDeBajaUnEmpleadoToolStripMenuItem_Click);
            // 
            // modificarUnEmpleadoToolStripMenuItem
            // 
            this.modificarUnEmpleadoToolStripMenuItem.Name = "modificarUnEmpleadoToolStripMenuItem";
            this.modificarUnEmpleadoToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.modificarUnEmpleadoToolStripMenuItem.Text = "Modificar un empleado...";
            this.modificarUnEmpleadoToolStripMenuItem.Click += new System.EventHandler(this.modificarUnEmpleadoToolStripMenuItem_Click);
            // 
            // productosToolStripMenuItem
            // 
            this.productosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.consultaDeStockToolStripMenuItem,
            this.toolStripMenuItem2,
            this.ventaToolStripMenuItem});
            this.productosToolStripMenuItem.Name = "productosToolStripMenuItem";
            this.productosToolStripMenuItem.Size = new System.Drawing.Size(73, 20);
            this.productosToolStripMenuItem.Text = "Productos";
            // 
            // consultaDeStockToolStripMenuItem
            // 
            this.consultaDeStockToolStripMenuItem.Name = "consultaDeStockToolStripMenuItem";
            this.consultaDeStockToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.consultaDeStockToolStripMenuItem.Text = "Consulta de stock...";
            this.consultaDeStockToolStripMenuItem.Click += new System.EventHandler(this.consultaDeStockToolStripMenuItem_Click);
            // 
            // toolStripMenuItem2
            // 
            this.toolStripMenuItem2.Name = "toolStripMenuItem2";
            this.toolStripMenuItem2.Size = new System.Drawing.Size(174, 6);
            // 
            // ventaToolStripMenuItem
            // 
            this.ventaToolStripMenuItem.Name = "ventaToolStripMenuItem";
            this.ventaToolStripMenuItem.Size = new System.Drawing.Size(177, 22);
            this.ventaToolStripMenuItem.Text = "Venta...";
            this.ventaToolStripMenuItem.Click += new System.EventHandler(this.ventaToolStripMenuItem_Click);
            // 
            // frmInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::AdvaProyecto.Properties.Resources.adva;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmInicio";
            this.Text = "Inicio";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem sistemaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem acecaDeToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem salirToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem empleadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaDeEmpleadosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem darDeAltaUnEmpleadoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem darDeBajaUnEmpleadoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem consultaDeStockToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;
        private System.Windows.Forms.ToolStripMenuItem ventaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem modificarUnEmpleadoToolStripMenuItem;
    }
}

