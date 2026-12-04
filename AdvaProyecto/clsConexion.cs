using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvaProyecto
{
    internal class clsConexion
    {
        //conectores
        public OleDbCommand comando = new OleDbCommand();
        public OleDbConnection conexion = new OleDbConnection();
        public OleDbDataAdapter adaptador = new OleDbDataAdapter();

        //string de conexion
        String conString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=empleados.accdb";


        //Propiedades
        public String conexionString
        {
            get { return conString; }
        }


    }
}
