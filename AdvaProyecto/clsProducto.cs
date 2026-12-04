using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdvaProyecto
{
    internal class clsProducto : clsConexion
    {
        String tab = "Productos";
        //Propiedad
        private String tabla
        {
            get { return tab; }
        }
        //funcion
        public String nombre(Int32 id)
        {
            try
            {
                String producto = "";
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
                        if(dr.GetInt32(0) == id)
                        {
                            producto = dr.GetString(1);
                        }
                    }
                }
                conexion.Close();
                return producto;

            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString());
                return null;
            }            
        }
        public void cargar(ComboBox combo)
        {
            try
            {
                conexion.ConnectionString = conexionString;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                adaptador = new OleDbDataAdapter(comando);
                DataSet ds = new DataSet();
                adaptador.Fill(ds);
                combo.DataSource = ds.Tables[0];
                combo.DisplayMember = "Producto";
                combo.ValueMember = "Id";
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Convert.ToString(ex));
            }
        }
    }
}
