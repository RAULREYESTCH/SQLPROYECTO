using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using pjGestionEmpleados.Datos;

namespace pjGestionEmpleados.Presentacion
{
    public partial class frmConectar : Form
    {
        public frmConectar()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection Sqlcon = new SqlConnection();

            Sqlcon = conexion.crearInstancia().CrearConexion();

            try
            {
                Sqlcon.Open();
                MessageBox.Show("conexion Exitosa");
            }
            catch (Exception ex) 
            {
                MessageBox.Show("conexion fallida");
                MessageBox.Show(ex.Message);    
            }
        }
    }
}
