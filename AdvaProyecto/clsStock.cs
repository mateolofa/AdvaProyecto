using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace AdvaProyecto
{
    internal class clsStock : clsConexion
    {
        clsProducto objPro = new clsProducto();
        String tab = "Stock";
        //Propiedad
        public String tabla
        {
            get { return tab; }
        }
        //Funciones
        public void listar(DataGridView grilla)
        {
            try
            {
                conexion.ConnectionString = conexionString;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                DataTable dt = new DataTable();
                adaptador = new OleDbDataAdapter(comando);
                adaptador.Fill(dt);
                grilla.Columns.Clear();
                grilla.Rows.Clear();
                foreach (DataColumn columna in dt.Columns)
                {
                    grilla.Columns.Add(columna.ColumnName, columna.ColumnName);
                }
                foreach (DataRow fila in dt.Rows)
                {
                    Int32 producto = Convert.ToInt32(fila[0]);
                    String NomProducto = objPro.nombre(producto);
                    Decimal moneda = Convert.ToDecimal(fila[2]);
                    grilla.Rows.Add(NomProducto, fila["Stock"], moneda.ToString("C2"));
                }
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public Decimal cargarPrecio(Int32 p)
        {
            try
            {
                Decimal precio = 0;
                conexion.ConnectionString = conexionString;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                OleDbDataReader dr = comando.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        if (p == dr.GetInt32(0))
                        {
                            precio = dr.GetDecimal(2);
                        }
                    }
                }
                conexion.Close();
                return precio;
            }
            catch (Exception ex)
            {
                MessageBox.Show(Convert.ToString(ex));
                return 0;
            }
        }
        public void cambiarStock(Int32 stock, Int32 cantidad, OleDbTransaction transaccion,OleDbConnection conexion)
        {
                comando.Connection = conexion;
                comando.Transaction = transaccion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                adaptador = new OleDbDataAdapter(comando);
                DataSet ds = new DataSet();
                adaptador.Fill(ds,tabla);
                DataTable dt = ds.Tables[tabla];
                if(dt.Rows.Count > 0)
                {
                    foreach(DataRow dr in dt.Rows)
                    {
                        if (Convert.ToInt32(dr["Producto"]) == stock)
                        {
                            dr["Stock"] = Convert.ToInt32(dr["Stock"]) - cantidad;
                        }
                    }
                }
                OleDbCommandBuilder builder = new OleDbCommandBuilder(adaptador);
                builder.GetUpdateCommand();
                adaptador.Update(ds, tabla);
        }
        public void modificarStock(Int32 stock, Int32 producto)
        {
            conexion.ConnectionString = conexionString;
            comando.Connection = conexion;
            conexion.Open();
            comando.CommandType = CommandType.TableDirect;
            comando.CommandText = tabla;
            adaptador = new OleDbDataAdapter(comando);
            DataSet ds = new DataSet();
            adaptador.Fill(ds, tabla);
            DataTable dt = ds.Tables[tabla];
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow fila in dt.Rows)
                {
                    if (Convert.ToInt32(fila["producto"]) == producto)
                    {
                        fila["Stock"] = Convert.ToInt32(fila["Stock"]) + stock;
                    }
                }
            }
            OleDbCommandBuilder builder = new OleDbCommandBuilder(adaptador);
            builder.GetUpdateCommand();
            adaptador .Update(ds, tabla);
            conexion.Close();
        }
        public void cargarGrafico(Chart grafico)
        {
            try
            {
                conexion.ConnectionString = conexionString;
                comando.Connection = conexion;
                //Datatables
                DataTable dtStock = new DataTable();
                DataTable dtProducto = new DataTable();
                //Carga tabla ventas
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                adaptador = new OleDbDataAdapter(comando);
                adaptador.Fill(dtStock);
                //Carga tabla productos
                comando.CommandText = "Productos";
                adaptador = new OleDbDataAdapter(comando);
                adaptador.Fill(dtProducto);
                //Carga Chart
                grafico.Series.Clear();
                Series serie = grafico.Series.Add("Stock");
                serie.ChartType = SeriesChartType.Column;

                foreach (DataRow producto in dtProducto.Rows)
                {
                    int id = Convert.ToInt32(producto["Id"]);
                    string nombre = producto["Producto"].ToString();

                    foreach (DataRow stock in dtStock.Rows)
                    {
                        int idStock = Convert.ToInt32(stock["Producto"]);

                        if (id == idStock)
                        {
                            int cantidad = Convert.ToInt32(stock["Stock"]);

                            serie.Points.AddXY(nombre, cantidad);
                            break;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            finally
            {
                if(conexion.State == ConnectionState.Open)
                {
                    conexion.Close();
                }
            }
        }
    }
}