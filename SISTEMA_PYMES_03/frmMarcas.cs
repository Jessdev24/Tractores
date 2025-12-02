using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SISTEMA_PYMES_03
{
    public partial class frmMarcas : Form
    {
        public frmMarcas()
        {
            InitializeComponent();
        }

        ClsMarca m = new ClsMarca();

        private void frmMarcas_Load(object sender, EventArgs e)
        {
            EstadoInicial();
            ActualizaDgMarcas();
            dgmarcas.AllowUserToAddRows = false;
        }
        void validarNumeros(KeyPressEventArgs e)
        {
            CultureInfo cc = System.Threading.Thread.CurrentThread.CurrentCulture;
            if (e.KeyChar == 8 || char.IsNumber(e.KeyChar)) // sin punto decimal-> || e.KeyChar.ToString() == cc.NumberFormat.NumberDecimalSeparator)
            { e.Handled = false; }
            else e.Handled = true;
        }
        private void btnsalir_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }


        public void EstadoInicial()
        {
            txtcodigo.TabIndex = 0;
            txtdescripcion.Enabled = false;
            btnguardar.Enabled = false;
            btnmodificar.Enabled = false;
            btneliminar.Enabled = false;
        }

        public void ActualizaDgMarcas()
        {
            dgmarcas.DataSource = m.Listado();
        }
        public void habilita()
        {
            txtdescripcion.Enabled = true;
        }
        private void dgmarcas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtcodigo.Text = dgmarcas.CurrentRow.Cells[0].Value.ToString();
            txtdescripcion.Text = dgmarcas.CurrentRow.Cells[1].Value.ToString();
            habilita();
            txtcodigo.Enabled = false;
            txtdescripcion.Focus();
        }
        private void txtcodigo_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                DataTable dt = m.Consultar(int.Parse(txtcodigo.Text));
                if (dt.Rows.Count > 0)
                {
                    txtdescripcion.Text = dt.Rows[0][1].ToString();
                    habilita();
                    txtcodigo.Enabled = false;
                    btnmodificar.Enabled = true;
                    btneliminar.Enabled = true;
                }
                else
                {
                    habilita();
                    txtdescripcion.Focus();
                    txtcodigo.Enabled = false;
                    btnguardar.Enabled = true;
                }
            }
        }

        private void txtdescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
                if (btnguardar.Enabled == true) btnguardar.Focus(); else btnmodificar.Focus();
        }

        public void limpiar()
        {
            txtcodigo.Clear();
            txtdescripcion.Clear();
        }
        public void deshabilitar()
        {
            txtdescripcion.Enabled = false;
        }
        private void btnguardar_Click_1(object sender, EventArgs e)
        {
            m.codigo = int.Parse(txtcodigo.Text);
            m.descripcion = txtdescripcion.Text;
            if (m.Guardar())
            {
                dgmarcas.DataSource = m.Listado();
                MessageBox.Show("Guardado con exito");
                btnguardar.Enabled = false;
                limpiar();
                deshabilitar();
                txtcodigo.Enabled = true;
                txtcodigo.Focus();
            }
        }
        private void btnmodificar_Click(object sender, EventArgs e)
        {
            m.codigo = int.Parse(txtcodigo.Text);
            m.descripcion = txtdescripcion.Text;
            if (m.Modificar())
            {
                dgmarcas.DataSource = m.Listado();
                MessageBox.Show("Modificado con exito");
                btnmodificar.Enabled = false;
                btneliminar.Enabled = false;
                limpiar();
                deshabilitar();
                txtcodigo.Enabled = true;
                txtcodigo.Focus();
            }
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            m.codigo = int.Parse(txtcodigo.Text);
            if (m.Eliminar(m.codigo))
            {
                dgmarcas.DataSource = m.Listado();
                MessageBox.Show("Eiminado con exito");
                btnmodificar.Enabled = false;
                btneliminar.Enabled = false;
                limpiar();
                deshabilitar();
                txtcodigo.Enabled = true;
                txtcodigo.Focus();
            }
        }
    }
}
