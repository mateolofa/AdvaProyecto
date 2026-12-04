using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AdvaProyecto
{
    internal class clsProcesos : clsConexion
    {
        clsProfesion objPro = new clsProfesion();
        //datos
        Int32 leg;
        Int32 dni;
        String nom;
        Decimal suel;
        int car;
        DateTime nac;
        String tab = "Empleados";
        bool vali = false;
        Int32 cantidad;
        //propiedades
        public Int32 legajo
        {
            set { leg =  value; }
            get {  return leg; }
        }
        public String tabla
        {
            get { return tab; }
        }
        public Int32 Dni
        {
            set { dni = value; }
            get { return dni; }
        }
        public String nombre
        {
            set { nom = value; }
            get { return nom; }
        }
        public Decimal sueldo
        {
            set { suel = value; }
            get { return suel; }
        }
        public Int32 cargo
        {
            set { car = value; }
            get { return car; }

        }
        public DateTime nacimiento
        {
            set { nac = value; }
            get { return nac; }
        }
        public bool validacion
        {
            set { vali = value; }
            get { return vali; }
        }
        public Int32 Cantidad
        {
            set {  cantidad = value; }
            get { return cantidad; }
        }
        //Funciones
        public void cargar()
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
                adaptador.Fill(ds, tabla);
                DataTable dt = ds.Tables[tabla];
                DataRow fila = dt.NewRow();
                fila["DNI"] = dni;
                fila["NombreApellido"] = nom;
                fila["Sueldo"] = suel;
                fila["Cargo"] = car;
                fila["Nacimiento"] = nac;
                dt.Rows.Add(fila);
                OleDbCommandBuilder cambios = new OleDbCommandBuilder(adaptador);
                cambios.GetInsertCommand();
                adaptador.Update(ds, tabla);
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void modificar(Int32 id)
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
                adaptador.Fill(ds,tabla);
                DataTable dt = ds.Tables[tabla];
                if(dt.Rows.Count > 0)
                {
                    foreach(DataRow dr in dt.Rows)
                    {
                        if (Convert.ToInt32(dr["Legajo"]) == id)
                        {
                            dr["DNI"] = dni;
                            dr["NombreApellido"] = nom;
                            dr["Sueldo"] = suel;
                            dr["Cargo"] = car;
                            dr["Nacimiento"] = nac;
                            break;
                        }
                    }
                }
                OleDbCommandBuilder cambios = new OleDbCommandBuilder(adaptador);
                cambios.GetInsertCommand();
                adaptador.Update(ds, tabla);
                conexion.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void verificarDni(Int32 dni)
        {
            try
            {
                conexion.ConnectionString = conexionString;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                OleDbDataReader dr = comando.ExecuteReader();
                vali = false;
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        if(dr.GetInt32(1) == dni)
                        {
                            vali = true;
                            return;
                        }
                    }
                }
                conexion.Close();
            }
            catch(Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }
        public void listar(DataGridView grilla)
        {
            try
            {
                grilla.Rows.Clear();
                conexion.ConnectionString = conexionString;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                adaptador = new OleDbDataAdapter(comando);
                DataSet ds = new DataSet();
                adaptador.Fill(ds,tabla);
                cantidad = 0;
                Int32 idTrabajo = 0;
                String nomTrabajo = "";
                if (ds.Tables[tabla].Rows.Count > 0)
                {
                    vali = true;
                    foreach (DataRow fila in ds.Tables[tabla].Rows)
                    {
                        idTrabajo = Convert.ToInt32(fila[4]);
                        nomTrabajo = objPro.IdentificarTrabajo(idTrabajo);
                        DateTime nacimiento = Convert.ToDateTime(fila[5]);
                        grilla.Rows.Add(fila["Legajo"], fila["DNI"], fila["NombreApellido"], fila["Sueldo"], nomTrabajo, nacimiento.ToString("dd/MM/yyyy"));
                        cantidad++;
                    }
                }
                else
                {
                    vali = false;
                    return;
                }
                    conexion.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void eliminarEmpleado(Int32 empleado)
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
                adaptador.Fill(ds,tabla);
                DataTable dt = ds.Tables[0];
                if(dt.Rows.Count > 0)
                {
                    foreach(DataRow fila in dt.Rows)
                    {
                        if (Convert.ToInt32(fila["Legajo"]) == empleado)
                        {
                            fila.Delete();
                            break;
                        }
                    }
                }
                OleDbCommandBuilder contructor = new OleDbCommandBuilder(adaptador);
                contructor.GetInsertCommand();
                adaptador.Update(ds,tabla);
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show (ex.ToString());
            }
        }
        public void buscarEmpleado(Int32 empleado)
        {
            try
            {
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
                        if (dr.GetInt32(0) == empleado)
                        {
                            dni = dr.GetInt32(1);
                            nom = dr.GetString(2);
                            suel = dr.GetDecimal(3);
                            car = Convert.ToInt32(dr.GetValue(4));
                            nac = Convert.ToDateTime(dr.GetValue(5));
                            break;

                        }
                    }
                    conexion.Close();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        public void CargaLegajo(ComboBox combo)
        {
            try
            {
                conexion.ConnectionString = conexionString;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                DataSet ds = new DataSet();
                adaptador = new OleDbDataAdapter(comando);
                adaptador.Fill(ds, tabla);
                combo.DataSource = ds.Tables[0];
                combo.DisplayMember = "Legajo";
                combo.ValueMember = "Legajo";
                conexion.Close();
            }
            catch(Exception e)
            {
                MessageBox.Show(e.ToString());
            }
        }
        public void reporte(string ruta)
        {
            try
            {
                conexion.ConnectionString = conexionString;
                conexion.Open();
                comando.Connection = conexion;
                comando.CommandType = CommandType.TableDirect;
                comando.CommandText = tabla;
                OleDbDataReader dr = comando.ExecuteReader();
                StreamWriter wr = new StreamWriter(ruta, false);
                Int32 empleados = 0;
                String Cargo = "";
                wr.WriteLine("Listado de empleados\n");
                wr.WriteLine("Legajo;DNI;Nombre y Apellido;Sueldo;Cargo;Nacimiento");
                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        Cargo = objPro.IdentificarTrabajo(Convert.ToInt32(dr.GetValue(4)));
                        wr.Write(dr.GetInt32(0));
                        wr.Write(";");
                        wr.Write(dr.GetInt32(1));
                        wr.Write(";");
                        wr.Write(dr.GetString(2));
                        wr.Write(";");
                        wr.Write(dr.GetDecimal(3).ToString("C2"));
                        wr.Write(";");
                        wr.Write(Cargo);
                        wr.Write(";");
                        wr.WriteLine((Convert.ToDateTime(dr.GetValue(5)).ToString("dd/MM/yyyy")));
                        cantidad++;
                    }
                }
                wr.WriteLine("Cantidad de empleados: ;;;;;" + cantidad.ToString());
                wr.Close();
                wr.Dispose();
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
    }
}
