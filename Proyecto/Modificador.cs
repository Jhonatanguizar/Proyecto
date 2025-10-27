using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_final_Administrador_de_pediatria
{
    internal class Modificador
    {
        private readonly string conexionabd;
        public Modificador(string conexionbd)
        {
            conexionbd = conexionabd;
        }
        public void InsertarPaciente(string nombre, string apellidop, string apellidom, string fec_nac, string genero, string status)
        {
            const string sql = @";
            insert into __ (nombre, apellidop, apellidom, fec_nac, genero, status)
            values(@nombre, @apellidop, @apellidom, @fec_nac, @genero)";

            using (var connection = new MySqlConnection(conexionabd))
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@apellidop", apellidop);
                cmd.Parameters.AddWithValue("@apellidom", apellidom);
                cmd.Parameters.AddWithValue("@fec_nac", fec_nac);
                cmd.Parameters.AddWithValue("@genero", genero);
                cmd.Parameters.AddWithValue("@status", status);


                connection.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void InsertarTutor(string nombrett, string apellidoptt, string apellidomtt, string fec_nactt, string telefono, string generott)
        {
            const string sql = @";

            Insert into __(nombrett, apellidoptt, apellidomtt, fec_nactt, telefono, generott)
            Values(@nombrett, @apellidoptt, @apellidomtt, @fec_nactt, @telefono, @generott)";
            using (var connection = new MySqlConnection(conexionabd))
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@nombrett", nombrett);
                cmd.Parameters.AddWithValue("@apellidoptt", apellidoptt);
                cmd.Parameters.AddWithValue("@apellidomtt", apellidomtt);
                cmd.Parameters.AddWithValue("@fec_nactt", fec_nactt);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@genero", generott);

                connection.Open();
                cmd.ExecuteNonQuery();

            }

        }

        public void CrearCita(int id_paciente, string id_pediatra, string fecha_cita, int codigo_cita, string estatus)
        {

            const string sql = @"
            INSERT INTO Citas (id_paciente, id_pediatra, fecha_cita, codigo_cita, estatus)
            VALUES (@id_paciente, @id_pediatra, @fecha_cita, @codigo_cita, @estatus);
            SELECT LAST_INSERT_ID();";

            using (var connection = new MySqlConnection(conexionabd))
            using (var cmd = new MySqlCommand(sql, connection))
            {

                cmd.Parameters.AddWithValue("@id_paciente", IdPaciente);
                cmd.Parameters.AddWithValue("@id_pediatra", IdPediatra);
                cmd.Parameters.AddWithValue("@fecha_cita", FechaCita);
                cmd.Parameters.AddWithValue("@codigo_cita", CodigoCita);
                cmd.Parameters.AddWithValue("@estatus", Estatus);
            } 
        }

        public void MostrarTodos()
        {
            const string sql = "SELECT id_paciente, nombre, apellidop, apellidom, fec_nac, genero, status FROM Pacientes ORDER BY fecha_creado"
            using (var connection = new MySqlConnection(conexionabd))
            using (var cmd = new MySqlCommand(sql, connection))

            {

            }
                var table = new DataTable();
        }
        }
    }
}
    



