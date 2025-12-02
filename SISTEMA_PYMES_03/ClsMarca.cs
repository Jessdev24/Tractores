using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_PYMES_03
{
    internal class ClsMarca
    {
        int co; //.... Codigo de la marca
        string de; //.... Descripción de la marca
       


        //Paso 4. Implementar las propiedades
        public int codigo { get { return this.co; } set { this.co = value; } }
        public string descripcion { get { return this.de; } set { this.de = value; } }
      
        //Paso 5. Implementar los metodos

        public bool Guardar()
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = miclase.conexion;
            cn.Open();
            MySqlCommand comando = new MySqlCommand();
            comando.Connection = cn;
            comando.CommandText = "Insert into MARCAS values (@co,@de)";
            comando.Parameters.AddWithValue("@co", this.co);
            comando.Parameters.AddWithValue("@de", this.de);
          
            int resultado;
            resultado = comando.ExecuteNonQuery();
            if (resultado > 0) return true; else return false;
        } // Fin del metodo Guardar()

        public bool Eliminar(int reg)
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = miclase.conexion;
            cn.Open();
            MySqlCommand comando = new MySqlCommand();
            comando.Connection = cn;
            comando.CommandText = "Delete from MARCAS where codigo=@co";
            comando.Parameters.AddWithValue("@co", reg);
            int resultado;
            resultado = comando.ExecuteNonQuery();
            if (resultado > 0) return true; else return false;
        } // fin del metodo Eliminar()

        public bool Modificar()
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = miclase.conexion;
            cn.Open();
            MySqlCommand comando = new MySqlCommand();
            comando.Connection = cn;
            comando.CommandText = "Update MARCAS set descripcion=@de where codigo=@co";
            comando.Parameters.AddWithValue("@co", this.co);
            comando.Parameters.AddWithValue("@de", this.de);
            

            int resultado;
            resultado = comando.ExecuteNonQuery();
            if (resultado > 0) return true; else return false;
        }

        public DataTable Listado()
        {
            DataTable dt = new DataTable();
            MySqlConnection cn = new MySqlConnection(miclase.conexion);
            using (cn)
            {
                MySqlCommand cmd = new MySqlCommand("Select * from Marcas", cn);
                MySqlDataAdapter adaptador = new MySqlDataAdapter(cmd);
                adaptador.Fill(dt);
                return dt;
            }
        }

        public DataTable Consultar(int reg)
        {
            DataTable dt = new DataTable();
            MySqlConnection cn = new MySqlConnection(miclase.conexion);
            using (cn)
            {
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM Marcas WHERE codigo = @co", cn);
                cmd.Parameters.AddWithValue("@co", reg);
                MySqlDataAdapter adaptador = new MySqlDataAdapter(cmd);
                adaptador.Fill(dt);
            }
            return dt;
        }


    }
}
