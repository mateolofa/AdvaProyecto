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
    public partial class frmBajaEmpleados : Form
    {
        clsProfesion objpro = new clsProfesion();
        clsProcesos objproc = new clsProcesos();
        public frmBajaEmpleados()
        {
            InitializeComponent();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                Int32 empleado = Convert.ToInt32(cmbLegajo.SelectedValue);
                DialogResult confirmacion = MessageBox.Show("¿Esta seguro de eliminar este empleado?","Confirmacion",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
                if(confirmacion == DialogResult.Yes)
                {
                    objproc.eliminarEmpleado(empleado);
                    MessageBox.Show("el empleado a sido eliminado con exito");
                    btnEliminar.Enabled = false;
                    limpiar();
                    cmbLegajo.Items.Clear();
                    objproc.CargaLegajo(cmbLegajo);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnVerificar_Click(object sender, EventArgs e)
        {
            try
            {
                Int32 empleado = Convert.ToInt32(cmbLegajo.SelectedValue);
                objproc.buscarEmpleado(empleado);
                lblDniR.Text = objproc.Dni.ToString();
                lblNacimientoR.Text = objproc.nacimiento.ToString();
                lblNombreR.Text = objproc.nombre.ToString();
                lblSueldoR.Text = objproc.sueldo.ToString("C2");
                String trabajo = Convert.ToString(objpro.IdentificarTrabajo(objproc.cargo));
                lblCargoR.Text = trabajo;
                btnEliminar.Enabled = true;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void limpiar()
        {
            lblCargoR.Text = "";
            lblNombreR.Text = "";
            lblDniR.Text = "";
            lblNacimientoR.Text = "";
            lblSueldoR.Text = "";
        }

        private void frmBajaEmpleados_Load(object sender, EventArgs e)
        {
            objproc.CargaLegajo(cmbLegajo);
            cmbLegajo.SelectedIndex = 0;
        }
    }
}
