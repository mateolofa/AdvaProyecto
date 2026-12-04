using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdvaProyecto
{
    public partial class frmVenta : Form
    {
        public frmVenta()
        {
            InitializeComponent();
        }
        clsProducto objProd = new clsProducto();
        clsStock objStock = new clsStock();
        clsVenta objVenta = new clsVenta();
        clsConexion objConexion = new clsConexion();
        bool cargaFinalizada = false;
        Decimal precio;
        Decimal total;
        private void button1_Click(object sender, EventArgs e)
        {
            Int32 producto = Convert.ToInt32(cmbProducto.SelectedValue);
            Int32 cantidad = Convert.ToInt32(txrCProducto.Text);
            Decimal total = Convert.ToInt32(lblTotalF.Text);
            objVenta.fecha = dtpFecha.Value;
            objVenta.total = total;
            objVenta.cantidad = cantidad;
            objVenta.idProducto = producto;
            OleDbTransaction transacion = null;
            try
            {
                objConexion.conexion.ConnectionString = objConexion.conexionString;
                objConexion.conexion.Open();
                transacion = objConexion.conexion.BeginTransaction();
                objVenta.agreagarVenta(transacion, objConexion.conexion);
                objStock.cambiarStock(producto, cantidad, transacion, objConexion.conexion);
                transacion.Commit();
                MessageBox.Show("Venta realizada con exito","Informacion",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                if (transacion != null)
                {
                    transacion.Rollback();
                }
                MessageBox.Show("Error en el proceso, venta no realizada", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                if(objConexion.conexion.State == ConnectionState.Open)
                {
                    objConexion.conexion.Close();
                }
            }
        }

        private void frmVenta_Load(object sender, EventArgs e)
        {
            objProd.cargar(cmbProducto);
            cargaFinalizada = true;
        }

        private void txrCProducto_TextChanged(object sender, EventArgs e)
        {
            if(txrCProducto.Text != "")
            {
                decimal n;
                if(!decimal.TryParse(txrCProducto.Text,out n))
                {
                    MessageBox.Show("Error en ingrese un valor numerico","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    txrCProducto.Focus();
                }
                else 
                {
                    if (txrCProducto.Text == null)
                    {
                        total = 0;
                        lblTotalF.Text = total.ToString();
                    }
                    else
                    {
                        total = 0;
                        decimal cantidad = Convert.ToDecimal(txrCProducto.Text);
                        total = precio * cantidad;
                        lblTotalF.Text = total.ToString();
                    }
                }
                button1.Enabled = true;
            }
        }
        private void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargaFinalizada == true && cmbProducto.SelectedValue != null)
            {
                Int32 producto = Convert.ToInt32(cmbProducto.SelectedValue);
                precio = objStock.cargarPrecio(producto);
                lblPrecioF.Text = precio.ToString();
                txrCProducto.Text = "";
            }
        }

        private void prtDocumento_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            clsVenta objventa = new clsVenta();

            objventa.imprimir(e);
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            try
            {
                    prtVentana.ShowDialog();
                    prtDocumento.PrinterSettings = prtVentana.PrinterSettings;
                    prtDocumento.DocumentName = "Reporte";
                    prtDocumento.Print();
                    MessageBox.Show("Reporte generado con exito", "Informacion", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error al imprimir, comuniquese a sistemas","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}
