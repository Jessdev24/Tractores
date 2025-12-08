using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SISTEMA_PYMES_03
{
    public partial class frmProyectos : Form
    {
        frmProyectos fp = new frmProyectos();
        public frmProyectos()
        {
            InitializeComponent();
        }

        public void EstadoInicial()
        {
            txtTelefono.TabIndex = 0;
            txtproyecto.Enabled = false;
            txtCompañia.Enabled = false;
            txtpresupuesto.Enabled = false;
            txtProdInteres.Enabled = false;
            txtCorreo.Enabled = false;
            btnguardar.Enabled = false;
            btnmodificar.Enabled = false;
            btneliminar.Enabled = false;

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            fp.proyecto = txtproyecto;
            if (fp.Eliminar(fp.proyecto))
            {
                MessageBox.Show("Eiminado con exito");
                btnmodificar.Enabled = false;
                btneliminar.Enabled = false;
                txtproyecto.Enabled = true;
                txtproyecto.Focus();
            }
        }

        private void txtproyecto_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpinicial_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtpresupuesto_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnguardar_Click(object sender, EventArgs e)
        {
            fp.txtTelefono = txtTelefono.Text;
            fp.txtproyecto = txtproyecto.Text;
            fp.txtpresupuesto = txtpresupuesto.Text;
            fp.txtCorreo = txtCorreo.Text;
            fp.txtProdInteres = txtProdInteres.Text;
            fp.dtpinicial = dtpinicial.Text;
            fp.dtpfinal = dtpfinal.Text;
            if (fp.Guardar())
            {
                MessageBox.Show("Guardado con exito");
                btnguardar.Enabled = false;
                txtproyecto.Enabled = true;
                txtproyecto.Focus();
            }
        }

        private void btnactualizar_Click(object sender, EventArgs e)
        {
            fp.txtTelefono = txtTelefono.Text;
            fp.txtproyecto = txtproyecto.Text;
            fp.txtpresupuesto = txtpresupuesto.Text;
            fp.txtCorreo = txtCorreo.Text;
            fp.txtProdInteres = txtProdInteres.Text;
            fp.dtpinicial = dtpinicial.Text;
            fp.dtpfinal = dtpfinal.Text;
            if (fp.Modificar())
            {
                MessageBox.Show("Modificado con exito");
                btnmodificar.Enabled = false;
                btneliminar.Enabled = false;
                txtproyecto.Enabled = true;
                txtproyecto.Focus();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
