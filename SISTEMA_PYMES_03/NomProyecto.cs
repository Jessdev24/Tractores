using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_PYMES_03
{
    internal class NomProyecto
    {
        private int id;
        private string pro;
        private string com;
        private string tel;
        private string FeI;
        private string FeF;
        private float pre;
        private string cor;
        private string PrI;
        public int idProyecto { get { return this.id; } set { this.id = value; } }
        public string proyecto { get { return this.pro; } set { this.pro = value; } }
        public  string compañia { get { return this.com; } set { this.com = value; } }
        public  string telefono { get { return this.tel; } set { this.tel = value; } }
        public  string FechaInicial { get { return this.FeI; } set { this.FeI = value; } }
        public  string FechaFinal { get { return this.FeF; } set { this.FeF = value; } }
        public  float presupuesto { get { return this.pre; } set { this.pre = value; } }
        public  string correo { get { return this.cor; } set { this.cor = value; } }
        public  string productoDeInteres { get { return this.PrI; } set { this.PrI = value; } }


        public bool Guardar()
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = miclase.conexion;
            cn.Open();
            MySqlCommand comando = new MySqlCommand();
            comando.Connection = cn;
            comando.CommandText = "Insert into PROYECTOS values (@pro,@com,@tel,@FeI,@FeF,@pre,@cor,@PrI)";
            comando.Parameters.AddWithValue("@co", this.pro);
            comando.Parameters.AddWithValue("@rf", this.com);
            comando.Parameters.AddWithValue("@no", this.tel);
            comando.Parameters.AddWithValue("@di", this.FeI);
            comando.Parameters.AddWithValue("@te", this.FeF);
            comando.Parameters.AddWithValue("@em", this.pre);
            comando.Parameters.AddWithValue("@co", this.cor);
            comando.Parameters.AddWithValue("@co", this.PrI);
            int resultado;
            resultado = comando.ExecuteNonQuery();
            if (resultado > 0) return true; else return false;
        }

    }
}
