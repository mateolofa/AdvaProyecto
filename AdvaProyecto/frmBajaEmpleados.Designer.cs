namespace AdvaProyecto
{
    partial class frmBajaEmpleados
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
            this.grbDatos = new System.Windows.Forms.GroupBox();
            this.cmbLegajo = new System.Windows.Forms.ComboBox();
            this.lblNombreR = new System.Windows.Forms.Label();
            this.lblNacimientoR = new System.Windows.Forms.Label();
            this.lblCargoR = new System.Windows.Forms.Label();
            this.lblSueldoR = new System.Windows.Forms.Label();
            this.lblDniR = new System.Windows.Forms.Label();
            this.lblLegajo = new System.Windows.Forms.Label();
            this.lblnac = new System.Windows.Forms.Label();
            this.lblCar = new System.Windows.Forms.Label();
            this.lblSuel = new System.Windows.Forms.Label();
            this.lbldni = new System.Windows.Forms.Label();
            this.lblnom = new System.Windows.Forms.Label();
            this.btnVerificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.grbDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbDatos
            // 
            this.grbDatos.Controls.Add(this.cmbLegajo);
            this.grbDatos.Controls.Add(this.lblNombreR);
            this.grbDatos.Controls.Add(this.lblNacimientoR);
            this.grbDatos.Controls.Add(this.lblCargoR);
            this.grbDatos.Controls.Add(this.lblSueldoR);
            this.grbDatos.Controls.Add(this.lblDniR);
            this.grbDatos.Controls.Add(this.lblLegajo);
            this.grbDatos.Controls.Add(this.lblnac);
            this.grbDatos.Controls.Add(this.lblCar);
            this.grbDatos.Controls.Add(this.lblSuel);
            this.grbDatos.Controls.Add(this.lbldni);
            this.grbDatos.Controls.Add(this.lblnom);
            this.grbDatos.Location = new System.Drawing.Point(12, 12);
            this.grbDatos.Name = "grbDatos";
            this.grbDatos.Size = new System.Drawing.Size(367, 245);
            this.grbDatos.TabIndex = 1;
            this.grbDatos.TabStop = false;
            this.grbDatos.Text = "Datos del empleado:";
            // 
            // cmbLegajo
            // 
            this.cmbLegajo.FormattingEnabled = true;
            this.cmbLegajo.Location = new System.Drawing.Point(164, 29);
            this.cmbLegajo.Name = "cmbLegajo";
            this.cmbLegajo.Size = new System.Drawing.Size(197, 21);
            this.cmbLegajo.TabIndex = 13;
            // 
            // lblNombreR
            // 
            this.lblNombreR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblNombreR.Location = new System.Drawing.Point(164, 62);
            this.lblNombreR.Name = "lblNombreR";
            this.lblNombreR.Size = new System.Drawing.Size(197, 23);
            this.lblNombreR.TabIndex = 12;
            this.lblNombreR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblNacimientoR
            // 
            this.lblNacimientoR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblNacimientoR.Location = new System.Drawing.Point(164, 213);
            this.lblNacimientoR.Name = "lblNacimientoR";
            this.lblNacimientoR.Size = new System.Drawing.Size(197, 23);
            this.lblNacimientoR.TabIndex = 11;
            this.lblNacimientoR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCargoR
            // 
            this.lblCargoR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblCargoR.Location = new System.Drawing.Point(164, 175);
            this.lblCargoR.Name = "lblCargoR";
            this.lblCargoR.Size = new System.Drawing.Size(197, 23);
            this.lblCargoR.TabIndex = 10;
            this.lblCargoR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSueldoR
            // 
            this.lblSueldoR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblSueldoR.Location = new System.Drawing.Point(164, 135);
            this.lblSueldoR.Name = "lblSueldoR";
            this.lblSueldoR.Size = new System.Drawing.Size(197, 23);
            this.lblSueldoR.TabIndex = 9;
            this.lblSueldoR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDniR
            // 
            this.lblDniR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblDniR.Location = new System.Drawing.Point(164, 97);
            this.lblDniR.Name = "lblDniR";
            this.lblDniR.Size = new System.Drawing.Size(197, 23);
            this.lblDniR.TabIndex = 8;
            this.lblDniR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblLegajo
            // 
            this.lblLegajo.Location = new System.Drawing.Point(6, 27);
            this.lblLegajo.Name = "lblLegajo";
            this.lblLegajo.Size = new System.Drawing.Size(100, 23);
            this.lblLegajo.TabIndex = 5;
            this.lblLegajo.Text = "Legajo:";
            this.lblLegajo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblnac
            // 
            this.lblnac.Location = new System.Drawing.Point(6, 213);
            this.lblnac.Name = "lblnac";
            this.lblnac.Size = new System.Drawing.Size(133, 23);
            this.lblnac.TabIndex = 4;
            this.lblnac.Text = "Fecha de nacimiento:";
            this.lblnac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCar
            // 
            this.lblCar.Location = new System.Drawing.Point(6, 175);
            this.lblCar.Name = "lblCar";
            this.lblCar.Size = new System.Drawing.Size(100, 23);
            this.lblCar.TabIndex = 3;
            this.lblCar.Text = "Cargo:";
            this.lblCar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSuel
            // 
            this.lblSuel.Location = new System.Drawing.Point(6, 135);
            this.lblSuel.Name = "lblSuel";
            this.lblSuel.Size = new System.Drawing.Size(100, 23);
            this.lblSuel.TabIndex = 2;
            this.lblSuel.Text = "Sueldo:";
            this.lblSuel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbldni
            // 
            this.lbldni.Location = new System.Drawing.Point(6, 97);
            this.lbldni.Name = "lbldni";
            this.lbldni.Size = new System.Drawing.Size(100, 23);
            this.lbldni.TabIndex = 1;
            this.lbldni.Text = "DNI:";
            this.lbldni.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblnom
            // 
            this.lblnom.Location = new System.Drawing.Point(6, 62);
            this.lblnom.Name = "lblnom";
            this.lblnom.Size = new System.Drawing.Size(100, 23);
            this.lblnom.TabIndex = 0;
            this.lblnom.Text = "Nombre y apellido:";
            this.lblnom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnVerificar
            // 
            this.btnVerificar.Location = new System.Drawing.Point(179, 263);
            this.btnVerificar.Name = "btnVerificar";
            this.btnVerificar.Size = new System.Drawing.Size(97, 33);
            this.btnVerificar.TabIndex = 11;
            this.btnVerificar.Text = "Verificar";
            this.btnVerificar.UseVisualStyleBackColor = true;
            this.btnVerificar.Click += new System.EventHandler(this.btnVerificar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Enabled = false;
            this.btnEliminar.Location = new System.Drawing.Point(282, 263);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(97, 33);
            this.btnEliminar.TabIndex = 12;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // frmBajaEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(397, 308);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnVerificar);
            this.Controls.Add(this.grbDatos);
            this.Name = "frmBajaEmpleados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Baja de Empleados";
            this.Load += new System.EventHandler(this.frmBajaEmpleados_Load);
            this.grbDatos.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbDatos;
        private System.Windows.Forms.Label lblnac;
        private System.Windows.Forms.Label lblCar;
        private System.Windows.Forms.Label lblSuel;
        private System.Windows.Forms.Label lbldni;
        private System.Windows.Forms.Label lblnom;
        private System.Windows.Forms.Button btnVerificar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label lblSueldoR;
        private System.Windows.Forms.Label lblDniR;
        private System.Windows.Forms.Label lblLegajo;
        private System.Windows.Forms.Label lblNacimientoR;
        private System.Windows.Forms.Label lblCargoR;
        private System.Windows.Forms.ComboBox cmbLegajo;
        private System.Windows.Forms.Label lblNombreR;
    }
}