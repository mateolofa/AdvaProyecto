namespace AdvaProyecto
{
    partial class frmModificarCli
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
            this.btnCargar = new System.Windows.Forms.Button();
            this.grbDatos = new System.Windows.Forms.GroupBox();
            this.cmbLegajo = new System.Windows.Forms.ComboBox();
            this.lblId = new System.Windows.Forms.Label();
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
            this.btnModificar = new System.Windows.Forms.Button();
            this.grbDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCargar
            // 
            this.btnCargar.Location = new System.Drawing.Point(171, 288);
            this.btnCargar.Name = "btnCargar";
            this.btnCargar.Size = new System.Drawing.Size(101, 31);
            this.btnCargar.TabIndex = 3;
            this.btnCargar.Text = "Cargar datos";
            this.btnCargar.UseVisualStyleBackColor = true;
            this.btnCargar.Click += new System.EventHandler(this.btnCargar_Click);
            // 
            // grbDatos
            // 
            this.grbDatos.Controls.Add(this.cmbLegajo);
            this.grbDatos.Controls.Add(this.lblId);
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
            this.grbDatos.Size = new System.Drawing.Size(367, 270);
            this.grbDatos.TabIndex = 2;
            this.grbDatos.TabStop = false;
            this.grbDatos.Text = "Datos de nuevo empleado:";
            // 
            // cmbLegajo
            // 
            this.cmbLegajo.FormattingEnabled = true;
            this.cmbLegajo.Location = new System.Drawing.Point(185, 33);
            this.cmbLegajo.Name = "cmbLegajo";
            this.cmbLegajo.Size = new System.Drawing.Size(142, 21);
            this.cmbLegajo.TabIndex = 12;
            // 
            // lblId
            // 
            this.lblId.Location = new System.Drawing.Point(14, 31);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(100, 23);
            this.lblId.TabIndex = 11;
            this.lblId.Text = "Legajo:";
            this.lblId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmbProfesion
            // 
            this.cmbProfesion.FormattingEnabled = true;
            this.cmbProfesion.Location = new System.Drawing.Point(185, 187);
            this.cmbProfesion.Name = "cmbProfesion";
            this.cmbProfesion.Size = new System.Drawing.Size(142, 21);
            this.cmbProfesion.TabIndex = 10;
            this.cmbProfesion.SelectedIndexChanged += new System.EventHandler(this.cmbProfesion_SelectedIndexChanged);
            // 
            // dtmNacimiento
            // 
            this.dtmNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtmNacimiento.Location = new System.Drawing.Point(185, 226);
            this.dtmNacimiento.Name = "dtmNacimiento";
            this.dtmNacimiento.Size = new System.Drawing.Size(142, 20);
            this.dtmNacimiento.TabIndex = 9;
            this.dtmNacimiento.Value = new System.DateTime(2026, 9, 7, 10, 21, 10, 0);
            // 
            // txtSuel
            // 
            this.txtSuel.Location = new System.Drawing.Point(185, 148);
            this.txtSuel.Name = "txtSuel";
            this.txtSuel.Size = new System.Drawing.Size(142, 20);
            this.txtSuel.TabIndex = 7;
            this.txtSuel.TextChanged += new System.EventHandler(this.txtSuel_TextChanged);
            // 
            // txtDni
            // 
            this.txtDni.Location = new System.Drawing.Point(185, 109);
            this.txtDni.Name = "txtDni";
            this.txtDni.Size = new System.Drawing.Size(142, 20);
            this.txtDni.TabIndex = 6;
            this.txtDni.TextChanged += new System.EventHandler(this.txtDni_TextChanged);
            // 
            // txtNac
            // 
            this.txtNac.Location = new System.Drawing.Point(185, 75);
            this.txtNac.Name = "txtNac";
            this.txtNac.Size = new System.Drawing.Size(142, 20);
            this.txtNac.TabIndex = 5;
            this.txtNac.TextChanged += new System.EventHandler(this.txtNac_TextChanged);
            // 
            // lblnac
            // 
            this.lblnac.Location = new System.Drawing.Point(14, 223);
            this.lblnac.Name = "lblnac";
            this.lblnac.Size = new System.Drawing.Size(133, 23);
            this.lblnac.TabIndex = 4;
            this.lblnac.Text = "Fecha de nacimiento:";
            this.lblnac.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCar
            // 
            this.lblCar.Location = new System.Drawing.Point(14, 185);
            this.lblCar.Name = "lblCar";
            this.lblCar.Size = new System.Drawing.Size(100, 23);
            this.lblCar.TabIndex = 3;
            this.lblCar.Text = "Cargo:";
            this.lblCar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSuel
            // 
            this.lblSuel.Location = new System.Drawing.Point(14, 145);
            this.lblSuel.Name = "lblSuel";
            this.lblSuel.Size = new System.Drawing.Size(100, 23);
            this.lblSuel.TabIndex = 2;
            this.lblSuel.Text = "Sueldo:";
            this.lblSuel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbldni
            // 
            this.lbldni.Location = new System.Drawing.Point(14, 107);
            this.lbldni.Name = "lbldni";
            this.lbldni.Size = new System.Drawing.Size(100, 23);
            this.lbldni.TabIndex = 1;
            this.lbldni.Text = "DNI:";
            this.lbldni.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblnom
            // 
            this.lblnom.Location = new System.Drawing.Point(14, 72);
            this.lblnom.Name = "lblnom";
            this.lblnom.Size = new System.Drawing.Size(100, 23);
            this.lblnom.TabIndex = 0;
            this.lblnom.Text = "Nombre y apellido:";
            this.lblnom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnModificar
            // 
            this.btnModificar.Enabled = false;
            this.btnModificar.Location = new System.Drawing.Point(278, 288);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(101, 31);
            this.btnModificar.TabIndex = 4;
            this.btnModificar.Text = "Modificar datos";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // frmModificarCli
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(387, 331);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnCargar);
            this.Controls.Add(this.grbDatos);
            this.Name = "frmModificarCli";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Modificar Cliente";
            this.Load += new System.EventHandler(this.frmModificarCli_Load);
            this.grbDatos.ResumeLayout(false);
            this.grbDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCargar;
        private System.Windows.Forms.GroupBox grbDatos;
        private System.Windows.Forms.DateTimePicker dtmNacimiento;
        private System.Windows.Forms.TextBox txtSuel;
        private System.Windows.Forms.TextBox txtDni;
        private System.Windows.Forms.TextBox txtNac;
        private System.Windows.Forms.Label lblnac;
        private System.Windows.Forms.Label lblCar;
        private System.Windows.Forms.Label lblSuel;
        private System.Windows.Forms.Label lbldni;
        private System.Windows.Forms.Label lblnom;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.ComboBox cmbLegajo;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.ComboBox cmbProfesion;
    }
}