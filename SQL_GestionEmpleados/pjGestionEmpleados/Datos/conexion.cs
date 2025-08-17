using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pjGestionEmpleados.Datos
{
    public class conexion
    {
        private string Base;
        private string Servidor;
        private string Usuario;
        private string Clave;
        private static conexion Con = null;

        //Contructor de la Clase
        private conexion()
        {
            this.Servidor = "DESKTOP-QED7UT7\\SQLCONNECTION";
            this.Base = "bd_gestion_empleados";
            this.Usuario = "Raul1";
            this.Clave = "123";

        }

        public SqlConnection CrearConexion()
        {
            SqlConnection cadena = new SqlConnection();
            try
            {
                cadena.ConnectionString = "Server=" + this.Servidor +
                                           "; Database=" + this.Base +
                                           "; user id=" + this.Usuario +
                                           "; password=" + this.Clave;
            }
            catch (Exception ex)
            {
                cadena = null;
                throw ex;
            }

            return cadena;
        }
        public static conexion crearInstancia()
        {
            if (Con == null)
            {
                Con = new conexion();
            }
            return Con;
        }
    }
}