using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//Paso 1. Agregar las librerías necesarias
using System.Data;
using MySql.Data.MySqlClient;

namespace SISTEMA_PYMES_03
{
    //Paso 2. Indicar sí es superclase o tomará herencia o dejarla como esta sí
    class ClsTractores
    {

        //Paso 3- Declarar las variables privadas que interactuarán con las          
        int id; //.... Codigo del articulo
        string co; //.... Descripción del articulo
        string mod;
        int an;
        string num;
        float pot; //..... Pcompra (Precio de compra)
        string tipom; //..... Pventa (Precio de venta)
        string trans; //..... Existencia
        string trac; //..... Stock mínimo
        int pe; //..... Stock máximo
        float horo; //....... Código del proveedor
        string fec;
        string esta;
        string ubic;
        float ppd;
        float pph;
        float depo;
        string obs;
        string mar;

        //Paso 4. Implementar las propiedades
        public int idtractores { get { return this.id; } set { this.id = value; } }
        public string codigo { get { return this.co; } set { this.co = value; } }
        public string modelo { get { return this.mod; } set { this.mod = value; } }
        public int anio { get { return this.an; } set { this.an = value; } }
        public string numeroserie { get { return this.num; } set { this.num = value; } }
        public float potencia { get { return this.pot; } set { this.pot = value; } }
        public string tipomotor { get { return this.tipom; } set { this.tipom = value; } }
        public string transmision { get { return this.trans; } set { this.trans = value; } }
        public string traccion { get { return this.trac; } set { this.trac = value; } }
        public int peso { get { return this.pe; } set { this.pe = value; } }
        public float horometro { get { return this.horo; } set { this.horo = value; } }
        public string fecha { get { return this.fec; } set { this.fec = value; } }
        public string estado { get { return this.esta; } set { this.esta = value; } }
        public string ubicacion { get { return this.ubic; } set { this.ubic = value; } }
        public float preciopordia { get { return this.ppd; } set { this.ppd = value; } }
        public float precioporhora { get { return this.pph; } set { this.pph = value; } }
        public float deposito { get { return this.depo; } set { this.depo = value; } }
        public string observaciones { get { return this.obs; } set { this.obs = value; } }
        public string marca { get { return this.mar; } set { this.mar = value; } }









        //Paso 5. Implementar los metodos

        public bool Guardar()
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = miclase.conexion;
            cn.Open();
            MySqlCommand comando = new MySqlCommand();
            comando.Connection = cn;
            comando.CommandText = "INSERT INTO tractores VALUES (@id,@co,@mod,@num,@tipom,@trans,@trac,@pe,@horo,@fec,@esta,@ubic,@ppd,@pph,@depo,@obs,@mar)";
            comando.Parameters.AddWithValue("@id", this.id);
            comando.Parameters.AddWithValue("@co", this.co);
            comando.Parameters.AddWithValue("@mod", this.mod);
            comando.Parameters.AddWithValue("@tipom", this.tipom);
            comando.Parameters.AddWithValue("@trans", this.trans);
            comando.Parameters.AddWithValue("@trac", this.trac);
            comando.Parameters.AddWithValue("@pe", this.pe);
            comando.Parameters.AddWithValue("@horo", this.horo);
            comando.Parameters.AddWithValue("@fec", this.fec);
            comando.Parameters.AddWithValue("@esta", this.esta);
            comando.Parameters.AddWithValue("@ubic", this.ubic);
            comando.Parameters.AddWithValue("@ppd", this.ppd);
            comando.Parameters.AddWithValue("@pph", this.pph);
            comando.Parameters.AddWithValue("@depo", this.depo);
            comando.Parameters.AddWithValue("@obs", this.obs);
            comando.Parameters.AddWithValue("@mar", this.mar);
            int resultado;
            resultado = comando.ExecuteNonQuery();
            if (resultado > 0) return true; else return false;
        } // Fin del metodo Guardar()

        public bool Eliminar (int reg)
        {
            MySqlConnection cn = new MySqlConnection();
            cn.ConnectionString = miclase.conexion;
            cn.Open();
            MySqlCommand comando = new MySqlCommand();
            comando.Connection = cn;
            comando.CommandText = "Delete from tractores where idtractores=@id";
            comando.Parameters.AddWithValue("@id", reg);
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
            comando.CommandText = "Update tractores set @co,@mod,@num,@tipom,@trans,@trac,@pe,@horo,@fec,@esta,@ubic,@ppd,@pph,@depo,@obs,@mar where idtractores=@id";
            comando.Parameters.AddWithValue("@id", this.id);
            comando.Parameters.AddWithValue("@co", this.co);
            comando.Parameters.AddWithValue("@mod", this.mod);
            comando.Parameters.AddWithValue("@tipom", this.tipom);
            comando.Parameters.AddWithValue("@trans", this.trans);
            comando.Parameters.AddWithValue("@trac", this.trac);
            comando.Parameters.AddWithValue("@pe", this.pe);
            comando.Parameters.AddWithValue("@horo", this.horo);
            comando.Parameters.AddWithValue("@fec", this.fec);
            comando.Parameters.AddWithValue("@esta", this.esta);
            comando.Parameters.AddWithValue("@ubic", this.ubic);
            comando.Parameters.AddWithValue("@ppd", this.ppd);
            comando.Parameters.AddWithValue("@pph", this.pph);
            comando.Parameters.AddWithValue("@depo", this.depo);
            comando.Parameters.AddWithValue("@obs", this.obs);
            comando.Parameters.AddWithValue("@mar", this.mar);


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
                MySqlCommand cmd = new MySqlCommand("Select * from tractores", cn);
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
                MySqlCommand cmd = new MySqlCommand("SELECT * FROM tractores WHERE idtractores = @id", cn);
                cmd.Parameters.AddWithValue("@id", reg);
                MySqlDataAdapter adaptador = new MySqlDataAdapter(cmd);
                adaptador.Fill(dt); 
            }
            return dt;
        }

      
    }
}
