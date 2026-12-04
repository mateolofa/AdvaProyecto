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
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
        }

        private void acecaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAcercaDe v = new frmAcercaDe();
            v.ShowDialog();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void consultaDeEmpleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmConsultaEmpelados v = new frmConsultaEmpelados();
            v.ShowDialog();
        }

        private void darDeAltaUnEmpleadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAltaEmpleado v = new frmAltaEmpleado();
            v.ShowDialog();
        }

        private void darDeBajaUnEmpleadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmBajaEmpleados v = new frmBajaEmpleados();
            v.ShowDialog();
        }

        private void consultaDeStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmStock v = new frmStock();
            v.ShowDialog();
        }

        private void ventaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmVenta v = new frmVenta();
            v.ShowDialog();
        }

        private void modificarUnEmpleadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmModificarCli v = new frmModificarCli();
            v.ShowDialog();
        }
    }
}
