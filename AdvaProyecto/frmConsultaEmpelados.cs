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
    public partial class frmConsultaEmpelados : Form
    {
        public frmConsultaEmpelados()
        {
            InitializeComponent();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            try
            {
                clsProcesos objpro = new clsProcesos();
                objpro.listar(dgvDatos);
                if(objpro.validacion == false)
                {
                    MessageBox.Show("No existen datos, comuniquese con sistemas", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    lblCanT.Text = objpro.Cantidad.ToString();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            clsProcesos objpro = new clsProcesos();
            SaveFileDialog guardar = new SaveFileDialog();

            guardar.Filter = "Archivo CSV (*.csv)|*.csv";
            guardar.Title = "Guardar reporte de empleados";
            guardar.FileName = "ReporteEmpleados.csv";
            guardar.DefaultExt = "csv";
            guardar.AddExtension = true;
            guardar.OverwritePrompt = true;

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                objpro.reporte(guardar.FileName);

                MessageBox.Show("Reporte generado correctamente");
            }
        }
    }
}
