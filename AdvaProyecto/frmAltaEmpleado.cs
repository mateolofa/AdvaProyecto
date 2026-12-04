using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdvaProyecto
{
    public partial class frmAltaEmpleado : Form
    {
        public frmAltaEmpleado()
        {
            InitializeComponent();
        }
        clsProfesion objPro = new clsProfesion();
        private void btnCargar_Click(object sender, EventArgs e)
        {
            try
            {
                int dni;
                if (!int.TryParse(txtDni.Text, out dni))
                {
                    MessageBox.Show(
                        "Debe ingresar un valor numérico válido.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtDni.Focus();

                    return;
                }
                decimal sueldo;
                if (!decimal.TryParse(txtSuel.Text, out sueldo))
                {
                    MessageBox.Show(
                        "Debe ingresar un valor numérico válido.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    txtSuel.Focus();

                    return;
                }
                clsProcesos objProcesos = new clsProcesos();
                objProcesos.nombre = txtNac.Text;
                objProcesos.Dni = Convert.ToInt32(txtDni.Text);
                objProcesos.sueldo = Convert.ToDecimal(txtSuel.Text);
                objProcesos.cargo = Convert.ToInt32(cmbProfesion.SelectedValue);
                objProcesos.nacimiento = dtmNacimiento.Value.Date;
                objProcesos.verificarDni(objProcesos.Dni);
                if (objProcesos.validacion == false) 
                {
                    objProcesos.cargar();
                    limpiar();
                    btnCargar.Enabled = false;
                    MessageBox.Show("Se dio de alta el empleado de manera correcta.", "Informacion.",
                        MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Dni ya ingresado, ingrese uno valido",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtDni.Text = "";
                    txtDni.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtNac_TextChanged(object sender, EventArgs e)
        {
            validar();
        }

        private void txtDni_TextChanged(object sender, EventArgs e)
        {
            validar();
        }

        private void txtSuel_TextChanged(object sender, EventArgs e)
        {
            validar();
        }

        private void txtCar_TextChanged(object sender, EventArgs e)
        {

        }
        private void validar()
        {
            if (txtNac.Text != "" && txtDni.Text != "" && txtSuel.Text != "")
            {
                btnCargar.Enabled = true;
            }
        }
        private void limpiar()
        {
            txtNac.Text = "";
            txtDni.Text = "";
            txtSuel.Text = "";
            dtmNacimiento.Value = DateTime.Now;
        }

        private void frmAltaEmpleado_Load(object sender, EventArgs e)
        {
            objPro.cargar(cmbProfesion);
        }
    }
}
