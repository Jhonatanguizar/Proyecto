using MySql.Data.MySqlClient;
using System.Data.SqlClient;

public class ConexionBD
{
    private static string cadena = "Server=localhost;Database=clinica;Uid=root;Pwd=contraseña;";
    public static MySqlConnection ObtenerConexion()
    {
        var conexion = new MySqlConnection(cadena);
        conexion.Open();
        return conexion;
    }
}
