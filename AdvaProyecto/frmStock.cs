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
    public partial class frmStock : Form
    {
        public frmStock()
        {
            InitializeComponent();
        }
        clsStock objStock = new clsStock();
        clsProducto objProducto = new clsProducto();
        private void btnListar_Click(object sender, EventArgs e)
        {
            objStock.listar(dgvGrilla);
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            Int32 producto = Convert.ToInt32(cmbProducto.SelectedValue);
            Int32 cantidad = Convert.ToInt32(txtCantidad.Text);
            objStock.modificarStock(cantidad, producto);
            MessageBox.Show("Modificacion realizada con exito", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtCantidad.Text = "";
            btnSumar.Enabled = false;
            btnQuitar.Enabled = false;
            objStock.listar(dgvGrilla);
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            Int32 producto = Convert.ToInt32(cmbProducto.SelectedValue);
            Int32 cantidad = -Convert.ToInt32(txtCantidad.Text);
            objStock.modificarStock(cantidad, producto);
            MessageBox.Show("Modificacion realizada con exito", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtCantidad.Text = "";
            btnSumar.Enabled = false;
            btnQuitar.Enabled = false;
            objStock.listar(dgvGrilla);
        }

        private void frmStock_Load(object sender, EventArgs e)
        {
            objProducto.cargar(cmbProducto);
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            if (txtCantidad.Text != "")
            {
                int n;
                if (!int.TryParse(txtCantidad.Text, out n))
                {
                    MessageBox.Show("Error en ingrese un valor numerico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtCantidad.Focus();
                }
                else
                {
                    btnQuitar.Enabled = true;
                    btnSumar.Enabled = true;
                }
            }
        }

        private void btnGraficar_Click(object sender, EventArgs e)
        {
            objStock.cargarGrafico(chrProductos);
        }
    }
}
