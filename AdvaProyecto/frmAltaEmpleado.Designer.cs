namespace AdvaProyecto
{
    partial class frmAltaEmpleado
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
            this.cmbProfesion = new System.Windows.Forms.ComboBox();
            this.dtmNacimiento = new System.Windows.Forms.DateTimePicker();
            this.txtSuel = new System.Windows.Forms.TextBox();
            this.txtDni = new System.Windows.Forms.TextBox();
            this.txtNac = new System.Windows.Forms.TextBox();
            this.lblnac = new System.Windows.Forms.Label();
            this.lblCar = new System.Windows.Forms.Label();
            this.lblSuel = new System.Windows.Forms.Label();
            this.lbldni = new System.Windows.Forms.Label();
            this.lblnom = new System.Windows.Forms.Label();
            this.btnCargar = new System.Windows.Forms.Button();
            this.grbDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // grbDatos
            // 
            this.grbDatos.Controls.Add(this.cmbProfesion);
            this.grbDatos.Controls.Add(this.dtmNacimiento);
            this.grbDatos.Controls.Add(this.txtSuel);
            this.grbDatos.Controls.Add(this.txtDni);
            this.grbDatos.Controls.Add(this.txtNac);
            this.grbDatos.Controls.Add(this.lblnac);
            this.grbDatos.Controls.Add(this.lblCar);
            this.grbDatos.Controls.Add(this.lblSuel);
            this.grbDatos.Controls.Add(this.lbldni);
            this.grbDatos.Controls.Add(this.lblnom);
            this.grbDatos.Location = new System.Drawing.Point(12, 12);
            this.grbDatos.Name = "grbDatos";
            this.grbDatos.Size = new System.Drawing.Size(367, 229);
            this.grbDatos.TabIndex = 0;
            this.grbDatos.TabStop = false;
            this.grbDatos.Text = "Datos de nuevo empleado:";
            // 
            // cmbProfesion
            // 
            this.cmbProfesion.FormattingEnabled = true;
            this.cmbProfesion.Location = new System.Drawing.Point(186, 147);
            this.cmbProfesion.Name = "cmbProfesion";
            this.cmbProfesion.Size = new System.Drawing.Size(142, 21);
            this.cmbProfesion.TabIndex = 10;
            // 
            // dtmNacimiento
            // 
            this.dtmNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtmNacimiento.Location = new System.Drawing.Point(186, 186);
            this.dtmNacimiento.Name = "dtmNacimiento";
            this.dtmNacimiento.Size = new System.Drawing.Size(142, 20);
            this.dtmNacimiento.TabIndex = 9;
            this.dtmNacimiento.Value = new System.DateTime(2026, 9, 7, 10, 21, 10, 0);
            // 
            // txtSuel
            // 
            this.txtSuel.Location = new System.Drawing.Point(186, 108);
            this.txtSuel.Name = "txtSuel";
            this.txtSuel.Size = new System.Drawing.Size(142, 20);
            this.txtSuel.TabIndex = 7;
            this.txtSuel.TextChanged += new System.EventHandler(this.txtSuel_TextChanged);
            // 
            // txtDni
            // 
            this.txtDni.Location = new System.Drawing.Point(186, 69);
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(142, 20);
            this.txtDni.TabIndex = 6;
            this.txtDni.TextChanged += new System.EventHandler(this.txtDni_TextChanged);
            // 
            // txtNac
            // 
            this.txtNac.Location = new System.Drawing.Point(186, 35);
            this.txtNac.Name = "txtNac";
            this.txtNac.Size = new System.Drawing.Size(142, 20);
            this.txtNac.TabIndex = 5;
            this.txtNac.TextChanged += new System.EventHandler(this.txtNac_TextChanged);
            // 
            // lblnac
            // 
            this.lblnac.Location = new System.Drawing.Point(15, 183);
            this.lblnac.Name = "lblnac";
            this.lblnac.Size = new System.Drawing.Size(133, 23);
            this.lblnac.TabIndex = 4;
            this.lblnac.Text = "Fecha de nacimiento:";
            this.lblnac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCar
            // 
            this.lblCar.Location = new System.Drawing.Point(15, 145);
            this.lblCar.Name = "lblCar";
            this.lblCar.Size = new System.Drawing.Size(100, 23);
            this.lblCar.TabIndex = 3;
            this.lblCar.Text = "Cargo:";
            this.lblCar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSuel
            // 
            this.lblSuel.Location = new System.Drawing.Point(15, 105);
            this.lblSuel.Name = "lblSuel";
            this.lblSuel.Size = new System.Drawing.Size(100, 23);
            this.lblSuel.TabIndex = 2;
            this.lblSuel.Text = "Sueldo:";
            this.lblSuel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbldni
            // 
            this.lbldni.Location = new System.Drawing.Point(15, 67);
            this.lbldni.Name = "lbldni";
            this.lbldni.Size = new System.Drawing.Size(100, 23);
            this.lbldni.TabIndex = 1;
            this.lbldni.Text = "DNI:";
            this.lbldni.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblnom
            // 
            this.lblnom.Location = new System.Drawing.Point(15, 32);
            this.lblnom.Name = "lblnom";
            this.lblnom.Size = new System.Drawing.Size(100, 23);
            this.lblnom.TabIndex = 0;
            this.lblnom.Text = "Nombre y apellido:";
            this.lblnom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCargar
            // 
            this.btnCargar.Enabled = false;
            this.btnCargar.Location = new System.Drawing.Point(278, 247);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(101, 31);
            this.btnCargar.TabIndex = 1;
            this.btnCargar.Text = "Cargar datos";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // frmAltaEmpleado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(394, 293);
            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.grbDatos);
            this.Name = "frmAltaEmpleado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alta de empleado";
            this.Load += new System.EventHandler(this.frmAltaEmpleado_Load);
            this.grbDatos.ResumeLayout(false);
            this.grbDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grbDatos;
        private System.Windows.Forms.Label lblnac;
        private System.Windows.Forms.Label lblCar;
        private System.Windows.Forms.Label lblSuel;
        private System.Windows.Forms.Label lbldni;
        private System.Windows.Forms.Label lblnom;
        private System.Windows.Forms.DateTimePicker dtmNacimiento;
        private System.Windows.Forms.TextBox txtSuel;
        private System.Windows.Forms.TextBox txtDni;
        private System.Windows.Forms.TextBox txtNac;
        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.ComboBox cmbProfesion;
    }
}