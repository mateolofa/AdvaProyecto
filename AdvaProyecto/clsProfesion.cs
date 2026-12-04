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
    internal class clsProfesion : clsConexion
    {
        //Variable
        String tab = "Profesion";
        //Propiedades
        public String tabla
        {
            get { return tab; }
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
                combo.DisplayMember = "Profesion";
                combo.ValueMember = "Id";
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(Convert.ToString(ex));
            }
        }
        public String IdentificarTrabajo(int Id)
        {
            try
            {
                String trabajo = "";
                conexion.ConnectionString= conexionString;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                OleDbDataReader dr = comando.ExecuteReader();
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        if(dr.GetInt32(0) == Id )
                        {
                            trabajo = dr.GetString(1);
                        }
                    }
                }
                conexion.Close();
                return trabajo;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return "";
            }
        }
    }
}
