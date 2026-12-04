using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AdvaProyecto
{
    internal class clsVenta : clsConexion
    {
        String tab = "Ventas";
        Int32 idProd;
        Int32 can;
        Decimal tot;
        DateTime fech;
        //Propiedad
        private String tabla
        {
            get { return tab; }
        }
        public Int32 idProducto
        {
            set { idProd = value; }
            get { return idProd; }
        }
        public Int32 cantidad
        {
            set { can = value; }
            get { return can; }
        }
        public Decimal total
        {
            set {  tot = value; }
            get { return tot; }
        }
        public DateTime fecha
        {
            set { fech = value; }
            get { return fech; }
        }

        //Funciones
        public void agreagarVenta(OleDbTransaction transaccion,OleDbConnection conexion)
        {
                comando.Connection = conexion;
                comando.Transaction = transaccion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                adaptador = new OleDbDataAdapter(comando);
                DataSet ds = new DataSet();
                adaptador.Fill(ds, tabla);
                DataTable dt = ds.Tables[tabla];
                DataRow fila = dt.NewRow();
                fila["IdProducto"] = idProd;
                fila["CantidadProducto"] = can;
                fila["Total"] = tot;
                fila["Fecha"] = fech;
                dt.Rows.Add(fila);
                OleDbCommandBuilder builder = new OleDbCommandBuilder(adaptador);
                builder.GetInsertCommand();
                adaptador.Update(ds, tabla);
        }
        public void imprimir(PrintPageEventArgs reporte)
        {
            Font titulo = new Font("Arial", 20);
            Font tituloDos = new Font("Arial", 12);
            Font letraTexto = new Font("Arial", 8);
            Int32 linea = 150;
            Int32 idProducto = 0;
            String producto;
            Int32 cantidad = 0;
            clsProducto objpro = new clsProducto();
            reporte.Graphics.DrawString("Listado de Ventas", titulo, Brushes.Black, 100, 50);
            reporte.Graphics.DrawString("IdVenta", tituloDos, Brushes.Black, 100, 100);
            reporte.Graphics.DrawString("Producto", tituloDos, Brushes.Black, 200, 100);
            reporte.Graphics.DrawString("Cant. de productos", tituloDos, Brushes.Black, 300, 100);
            reporte.Graphics.DrawString("Precio total", tituloDos, Brushes.Black, 500, 100);
            reporte.Graphics.DrawString("Fecha", tituloDos, Brushes.Black, 600, 100);
            conexion.ConnectionString = conexionString;
            comando.Connection = conexion;
            comando.CommandType = CommandType.TableDirect;
            comando.CommandText = tabla;
            adaptador = new OleDbDataAdapter(comando);
            DataSet ds = new DataSet();
            adaptador.Fill(ds, tabla);
            if (ds.Tables[tabla].Rows.Count > 0)
            {
                foreach(DataRow fila in ds.Tables[tabla].Rows)
                {
                    idProducto = Convert.ToInt32(fila["IdProducto"]);
                    producto = objpro.nombre(idProducto);
                    reporte.Graphics.DrawString(fila["IdVenta"].ToString(),letraTexto,Brushes.Black, 120, linea);
                    reporte.Graphics.DrawString(producto.ToString(), letraTexto, Brushes.Black, 200, linea);
                    reporte.Graphics.DrawString(fila["CantidadProducto"].ToString() + " .L", letraTexto, Brushes.Black, 350, linea);
                    reporte.Graphics.DrawString("$ " + fila["Total"].ToString(), letraTexto, Brushes.Black, 500, linea);
                    reporte.Graphics.DrawString(fila["Fecha"].ToString(), letraTexto, Brushes.Black, 600, linea);
                    linea += 30; 
                    cantidad++;
                }
            }
            reporte.Graphics.DrawString("Cantidad de ventas realizadas: ", letraTexto, Brushes.Black, 100, linea);
            reporte.Graphics.DrawString(cantidad.ToString(), letraTexto, Brushes.Black, 500 , linea);
            conexion.Close();
        }
    }
}
