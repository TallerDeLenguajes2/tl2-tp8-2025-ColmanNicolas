
using Microsoft.Data.Sqlite;
using SQLitePCL;
using tl2_tp8_2025_ColmanNicolas.Interfaces;
using tl2_tp8_2025_ColmanNicolas.Models;

namespace tl2_tp8_2025_ColmanNicolas.Repositorios
{
    public class UsuarioRepository : IUserRepository
    {

        private readonly string _cadenaConexion = "Data Source=Tienda_final.db";

        Usuario IUserRepository.GetUser(string usuario, string contrasenia)
        {
            Usuario user = null;
            string sql = "Select IdUser, Nombre,User,Pass,Rol from Usuarios where User = @usuario AND Pass = @contrasenia";

            using var conexion = new SqliteConnection(_cadenaConexion);
            conexion.Open();
            using var cmd = new SqliteCommand(sql, conexion);
            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@contrasenia", contrasenia);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                user = new Usuario
                {
                    IdUser = reader.GetInt32(0),
                    Nombre = reader.GetString(1),
                    User = reader.GetString(2),
                    Pass = reader.GetString(3),
                    Rol = reader.GetString(4)
                };
            }
            return user;
        }
    }
}