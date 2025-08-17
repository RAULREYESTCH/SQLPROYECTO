using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using pjGestionEmpleados.Entidades;

namespace pjGestionEmpleados.Datos
{
    public class D_Empleados
    {
        public DataTable Listar_Empleados(string cBusqueda) {
            SqlDataReader resultado;
            DataTable tabla = new DataTable();
            SqlConnection Sqlcon = new SqlConnection();

            try
            {
                Sqlcon = conexion.crearInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("SP_LISTAR_EMPLEADOS", Sqlcon);
                comando.CommandType= CommandType.StoredProcedure;

                comando.Parameters.Add("@cBusqueda", SqlDbType.VarChar).Value = cBusqueda;
                Sqlcon.Open();

                resultado = comando.ExecuteReader();
                tabla.Load(resultado);

                return tabla;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw ex;
            }
            finally
            {
                if (Sqlcon.State == ConnectionState.Open) 
                    Sqlcon.Close();
            }
        
        }

        public string Guardar_Empleado(E_Empleado empleado) 
        {
            string respuesta = "";
            SqlConnection Sqlcon = new SqlConnection();

            try
            {
                Sqlcon = conexion.crearInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("SP_GUARDAR_EMPLEADOS", Sqlcon);
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@cNombre", SqlDbType.VarChar).Value = empleado.Nombre_Empleado;
                comando.Parameters.Add("@cDireccion", SqlDbType.VarChar).Value = empleado.Direccion_Empleado;
                comando.Parameters.Add("@dFechaNacimiento", SqlDbType.Date).Value = empleado.Fecha_Empleado;
                comando.Parameters.Add("@nSalario", SqlDbType.Money).Value = empleado.Salario_Empleado;
                comando.Parameters.Add("@cTelefono", SqlDbType.VarChar).Value = empleado.telefono_empleado;
                comando.Parameters.Add("@nIdDepartamento", SqlDbType.Int).Value = empleado.ID_Departamento;
                comando.Parameters.Add("@nIdCargo", SqlDbType.Int).Value = empleado.ID_Cargo;

                Sqlcon.Open();
                respuesta = comando.ExecuteNonQuery() >= 1 ? "OK" : "Los Datos no se pudieron registrar";
                }
            catch (Exception ex)
            {
                respuesta = ex.Message;
            }
            finally
            {
                if (Sqlcon.State == ConnectionState.Open) Sqlcon.Close();
            }

            return respuesta;
            }
        public string Actualizar_Empleado(E_Empleado empleado)
        {
            string respuesta = "";
            SqlConnection Sqlcon = new SqlConnection();

            try
            {
                Sqlcon = conexion.crearInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("SP_ACTUALIZAR_EMPLEADOS", Sqlcon);
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@nIdEmpleado", SqlDbType.Int).Value = empleado.ID_Empleado;
                comando.Parameters.Add("@cNombre", SqlDbType.VarChar).Value = empleado.Nombre_Empleado;
                comando.Parameters.Add("@cDireccion", SqlDbType.VarChar).Value = empleado.Direccion_Empleado;
                comando.Parameters.Add("@dFechaNacimiento", SqlDbType.Date).Value = empleado.Fecha_Empleado;
                comando.Parameters.Add("@nSalario", SqlDbType.Money).Value = empleado.Salario_Empleado;
                comando.Parameters.Add("@cTelefono", SqlDbType.VarChar).Value = empleado.telefono_empleado;
                comando.Parameters.Add("@nIdDepartamento", SqlDbType.Int).Value = empleado.ID_Departamento;
                comando.Parameters.Add("@nIdCargo", SqlDbType.Int).Value = empleado.ID_Cargo;

                Sqlcon.Open();
                respuesta = comando.ExecuteNonQuery() >= 1 ? "OK" : "Los Datos no se pudieron registrar";
            }
            catch (Exception ex)
            {
                respuesta = ex.Message;
            }
            finally
            {
                if (Sqlcon.State == ConnectionState.Open) Sqlcon.Close();
            }

            return respuesta;
        }

        public string  Desactivar_Empleado (int iCodigoEmpleado)
        {
            string respuesta = "";
            SqlConnection Sqlcon = new SqlConnection();

            try
            {
                Sqlcon = conexion.crearInstancia().CrearConexion();
                SqlCommand comando = new SqlCommand("SP_DESACTIVAR_EMPLEADOS", Sqlcon);
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@nIdEmpleado", SqlDbType.Int).Value = iCodigoEmpleado;
                

                Sqlcon.Open();
                respuesta = comando.ExecuteNonQuery() >= 1 ? "OK" : "Los Datos no se pudieron registrar";
            }
            catch (Exception ex)
            {
                respuesta = ex.Message;
            }
            finally
            {
                if (Sqlcon.State == ConnectionState.Open) Sqlcon.Close();
            }

            return respuesta;
        }
    }
}

