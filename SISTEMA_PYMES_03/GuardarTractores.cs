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
    public partial class GuardarTractores : Form
    {
        public GuardarTractores()
        {
            InitializeComponent();
        }

        ClsTractores t = new ClsTractores();
        private void GuardarTractores_Load(object sender, EventArgs e)
        {

        }

        public void EstadoInicial()
        {
            btnguardar.Enabled = false;
            btneditar.Enabled = false;
            btncancelar.Enabled = true;
            btnimagen.Enabled = true;
        }

        private void btnguardar_Click(object sender, EventArgs e)
        {

        }

        /* private void btnguardar_Click(object sender, EventArgs e)
         {
             t.codigo = int.Parse(txtcodigo.Text);
             t.modelo = txtmodelo.Text;
             t.nombre = txtnombre.Text;
             t.anio = nudanio.Text;
             t.numeroserie = txtnumeroserie.Text;
             t.estado = cmbestado.Text;
             t.horometro = nudhorasuso.Text;
             t.fecha = dtpfecha.Text;
             t.preciopordia = txtpreciodia.Text;
             t.precioporhora = txtprediohora.Text;
             t.tipomotor = cmbmotor.Text;
             t.potencia = nudpotencia.Text;
             t.peso = nudpeso.Text;
             t.traccion = cm.Text;
             t.marca = cmbmarca.Text;
             t.marca = cmbmarca.Text;

             if (c.Guardar())
             {
                 dgclientes.DataSource = c.Listado();
                 MessageBox.Show("Guardado con exito");
                 btnguardar.Enabled = false;
                 limpiar();
                 deshabilitar();
                 txtcodigo.Enabled = true;
                 txtcodigo.Focus();
             }
         }*/
    }
}
