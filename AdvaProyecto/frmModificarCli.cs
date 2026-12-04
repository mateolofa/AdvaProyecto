using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdvaProyecto
{
    public partial class frmModificarCli : Form
    {
        public frmModificarCli()
        {
            InitializeComponent();
        }
        clsProcesos objPro = new clsProcesos();
        clsProfesion objProf = new clsProfesion();
        private void btnCargar_Click(object sender, EventArgs e)
        {
            Int32 combo = Convert.ToInt32(cmbLegajo.SelectedValue);
            objPro.buscarEmpleado(combo);
            txtDni.Text = objPro.Dni.ToString();
            txtNac.Text =  objPro.nombre;
            txtSuel.Text = objPro.sueldo.ToString("C2");
            cmbProfesion.SelectedValue = objPro.cargo;
            dtmNacimiento.Value = objPro.nacimiento;
        }

        private void frmModificarCli_Load(object sender, EventArgs e)
        {
            objPro.CargaLegajo(cmbLegajo);
            objProf.cargar(cmbProfesion);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            int dni;
            if(!int.TryParse(txtDni.Text, NumberStyles.Currency,CultureInfo.CurrentCulture, out dni))
            {
                MessageBox.Show("Dni no valido, ingrese valores correctos","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDni.Text = "";
                txtDni.Focus();
            }
            decimal sueldo;
            if(!decimal.TryParse(txtSuel.Text, NumberStyles.Currency, CultureInfo.CurrentCulture, out sueldo))
            {
                MessageBox.Show("Valores de sueldo no valido, ingrese valores correctos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSuel.Text = "";
                txtSuel.Focus();
            }
            else
            {
                if(decimal.Parse(txtSuel.Text, NumberStyles.Currency, CultureInfo.CurrentCulture) <= 0)
                {
                    MessageBox.Show("Ingrese un valor mas alto","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    txtSuel.Text = "";
                    txtSuel.Focus();
                }
            }
            objPro.nombre = txtNac.Text;
            objPro.Dni = Convert.ToInt32(txtDni.Text);
            objPro.sueldo = decimal.Parse(txtSuel.Text, NumberStyles.Currency,CultureInfo.CurrentCulture);
            objPro.cargo = Convert.ToInt32(cmbProfesion.SelectedValue);
            objPro.nacimiento = Convert.ToDateTime(dtmNacimiento.Value.Date);
            Int32 legajo = Convert.ToInt32(cmbLegajo.SelectedValue);
            objPro.modificar(legajo);
            objPro.CargaLegajo(cmbLegajo);
            MessageBox.Show("Base de datos modificada con exito","Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void validar()
        {
            if(txtNac.Text != "" && txtDni.Text != "" && txtSuel.Text != "")
            {
                btnModificar.Enabled = true;
            }
        }
        private void cmbProfesion_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
