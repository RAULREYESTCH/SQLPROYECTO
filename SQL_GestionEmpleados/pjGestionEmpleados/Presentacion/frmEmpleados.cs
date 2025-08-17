using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using pjGestionEmpleados.Datos;
using pjGestionEmpleados.Entidades;

namespace pjGestionEmpleados.Presentacion
{
    public partial class frmEmpleados : Form
    {
        public frmEmpleados()
        {
            InitializeComponent();
        }
        #region "Varibles"
        int iCodigoEmpleado = 0;

        bool bEstadoGuardar = true;
        
        #endregion
        
        
        #region "Metodos"
        private void Cargar_Empleados(string cBusqueda)
        {
            D_Empleados Datos = new D_Empleados();
            DgvLista.DataSource = Datos.Listar_Empleados(cBusqueda);

            FormatoListaEmpleados();
        }
        private void FormatoListaEmpleados()
        {
            DgvLista.Columns[0].Width = 45;
            DgvLista.Columns[1].Width = 160;
            DgvLista.Columns[2].Width = 160;
            DgvLista.Columns[5].Width = 160;
            DgvLista.Columns[6].Width = 160;
        }    
        private void CargarDepartamentos()
        {
            D_Departamentos Datos = new D_Departamentos();
            CmbDepartamento.DataSource = Datos.Listar_Departamentos();
            CmbDepartamento.ValueMember = "id_departamento";
            CmbDepartamento.DisplayMember = "nombre_departamento";
            CmbDepartamento.SelectedIndex = -1;
        }
        private void CargarCargos()
        {
            D_Cargos Datos = new D_Cargos();
            CmbCargo.DataSource = Datos.Listar_Cargos();
            CmbCargo.ValueMember = "id_cargo";
            CmbCargo.DisplayMember = "nombre_cargo";
            CmbCargo.SelectedIndex = -1;
        }
        private void activarTextos(bool bEstado)
        {
            TxtNombre.Enabled = bEstado;
            TxtDireccion.Enabled = bEstado;
            TxtTelefono.Enabled = bEstado;
            TxtSalario.Enabled = bEstado;
            CmbDepartamento.Enabled = bEstado;
            CmbCargo.Enabled = bEstado;
            DtpNacimiento.Enabled = bEstado;

            TxtBuscar.Enabled = !bEstado;
        }

        private void activarBotones(bool bEstado)
        {
            btnNuevo.Enabled = bEstado;
            BtnActualizar.Enabled = bEstado;
            BtnEliminar.Enabled = bEstado;
            BtnReporte.Enabled = bEstado;

            BtnGuardar.Visible = !bEstado;
            BtnCancelar.Visible = !bEstado;
        }

        private void seleccionarEmpleados()
        {
            iCodigoEmpleado = Convert.ToInt32(DgvLista.CurrentRow.Cells["ID"].Value);

            TxtNombre.Text = Convert.ToString(DgvLista.CurrentRow.Cells["Nombre"].Value);
            TxtDireccion.Text = Convert.ToString(DgvLista.CurrentRow.Cells["Dirección"].Value);
            TxtTelefono.Text = Convert.ToString(DgvLista.CurrentRow.Cells["Teléfono"].Value);
            TxtSalario.Text = Convert.ToString(DgvLista.CurrentRow.Cells["Salario"].Value);
            CmbDepartamento.Text = Convert.ToString(DgvLista.CurrentRow.Cells["Departamento"].Value);
            CmbCargo.Text = Convert.ToString(DgvLista.CurrentRow.Cells["Salario"].Value);
            DtpNacimiento.Value = Convert.ToDateTime(DgvLista.CurrentRow.Cells["Fecha Nacimiento"].Value);
        }
        private void Limpiar()
        {
            TxtNombre.Clear();
            TxtDireccion.Clear();
            TxtTelefono.Clear();
            TxtSalario.Clear();
            TxtBuscar.Clear();

            CmbDepartamento.SelectedIndex = -1;
            CmbCargo.SelectedIndex = -1;

            DtpNacimiento.Value = DateTime.Now;

            iCodigoEmpleado = 0;
        }
        private void GuardarEmpleados()
        {
            E_Empleado Empleado = new E_Empleado();

            Empleado.Nombre_Empleado = TxtNombre.Text;
            Empleado.Direccion_Empleado = TxtDireccion.Text;
            Empleado.telefono_empleado = TxtTelefono.Text;
            Empleado.Salario_Empleado = Convert.ToDecimal (TxtSalario.Text);
            Empleado.Fecha_Empleado = DtpNacimiento.Value;
            Empleado.ID_Departamento = Convert.ToInt32 (CmbDepartamento.SelectedValue);
            Empleado.ID_Cargo = Convert.ToInt32 (CmbCargo.SelectedValue);

            D_Empleados Datos = new D_Empleados();
            string respuesta = Datos.Guardar_Empleado(Empleado);

            if(respuesta == "OK")
            {
                Cargar_Empleados("%");
                Limpiar();
                activarTextos(false);
                activarBotones(true);

                MessageBox.Show("Datos Guardados Correctamente", "Sistema Gestion Empleados", MessageBoxButtons.OK
                    , MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(respuesta, "Sistema Gestion Empleados", MessageBoxButtons.OK
                    , MessageBoxIcon.Information);
            }
        }

        private void ActualizarEmpleados()
        {
            E_Empleado Empleado = new E_Empleado();

            Empleado.ID_Empleado = iCodigoEmpleado;
            Empleado.Nombre_Empleado = TxtNombre.Text;
            Empleado.Direccion_Empleado = TxtDireccion.Text;
            Empleado.telefono_empleado = TxtTelefono.Text;
            Empleado.Salario_Empleado = Convert.ToDecimal(TxtSalario.Text);
            Empleado.Fecha_Empleado = DtpNacimiento.Value;
            Empleado.ID_Departamento = Convert.ToInt32(CmbDepartamento.SelectedValue);
            Empleado.ID_Cargo = Convert.ToInt32(CmbCargo.SelectedValue);

            D_Empleados Datos = new D_Empleados();
            string respuesta = Datos.Actualizar_Empleado(Empleado);

            if (respuesta == "OK")
            {
                Cargar_Empleados("%");
                Limpiar();
                activarTextos(false);
                activarBotones(true);

                MessageBox.Show("Datos Actualizados Correctamente", "Sistema Gestion Empleados", MessageBoxButtons.OK
                    , MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(respuesta, "Sistema Gestion Empleados", MessageBoxButtons.OK
                    , MessageBoxIcon.Information);
            }
        }

        private void Desactivar_Empleados(int iCodigoEmpleado)
        {
            E_Empleado Empleado = new E_Empleado();

            D_Empleados Datos = new D_Empleados();
            string respuesta = Datos.Desactivar_Empleado(iCodigoEmpleado);

            if (respuesta == "OK")
            {
                Cargar_Empleados("%");
                Limpiar();
                activarTextos(false);
                activarBotones(true);

                MessageBox.Show("Registro Eliminado Correctamente", "Sistema Gestion Empleados", MessageBoxButtons.OK
                    , MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(respuesta, "Sistema Gestion Empleados", MessageBoxButtons.OK
                    , MessageBoxIcon.Information);
            }
        }

        private bool validarTextos()
        {
            bool hayTextosVacios = false;
            if (string.IsNullOrEmpty(TxtNombre.Text)) hayTextosVacios = true;
            if (string.IsNullOrEmpty(TxtTelefono.Text)) hayTextosVacios = true;
            if (string.IsNullOrEmpty(TxtSalario.Text)) hayTextosVacios = true;

            return hayTextosVacios;
        }
        #endregion


        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void frmEmpleados_Load(object sender, EventArgs e)
        {
            Cargar_Empleados("%");
            CargarDepartamentos();
            CargarCargos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Cargar_Empleados(TxtBuscar.Text);
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            bEstadoGuardar = true;
            iCodigoEmpleado = 0;
            activarTextos(true);
            activarBotones(false);
            Limpiar();
            TxtNombre.Select();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            bEstadoGuardar = true;
            iCodigoEmpleado = 0;

            activarTextos(false);
            activarBotones(true);

            Limpiar();
        }

        private void DgvLista_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            seleccionarEmpleados();
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            if(iCodigoEmpleado == 0)
            {
                MessageBox.Show("Selecciona un registro", "Sistema de Gestion de Empleados", MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
            else
            {
                bEstadoGuardar = false;

                activarTextos(true);
                activarBotones(false);

                TxtNombre.Select();
            }
               
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            if (validarTextos())
            {
                MessageBox.Show("Hay campos vacios, debes llenar todos los campos (*) obligatorios", "Sistema Gestios de Empresa",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (bEstadoGuardar)
                {
                    GuardarEmpleados();
                }
                else
                {
                    ActualizarEmpleados();
                }
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (iCodigoEmpleado == 0)
            {
                MessageBox.Show("Selecciona un registro", "Sistema de Gestion de Empleados", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            else
            {
                DialogResult Resultado = MessageBox.Show("¿Estas seguro de eliminar este registro?", "Sistema de Gestion de Empleados", MessageBoxButtons.YesNo,
                       MessageBoxIcon.Information);

                if(Resultado == DialogResult.Yes)
                {
                    Desactivar_Empleados(iCodigoEmpleado);
                }
            }
        }
    }
}
