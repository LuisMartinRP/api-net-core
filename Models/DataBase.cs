using Npgsql;
using System.Data;

namespace ApiTenis.Models
{
    public class DataBase
    {
        private static string connectionString = "server = localhost; port = 5432;Database=tenis;User ID=postgres;Password=;Include Error Detail=true;";
        public List<T> EjecutarSelect<T>(
            string query,
            Func<NpgsqlDataReader, T> map
        )
        {
            var result = new List<T>();

            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();

            using var command = new NpgsqlCommand(query, connection);
            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                result.Add(map(reader));
            }

            return result;
        }

        public List<T> EjecutarSelectWithParams<T>(
            string query,
            Dictionary<string, object> parametros,
            Func<IDataReader, T> map)
        {
            List<T> lista = new();

            using var conn = new NpgsqlConnection(connectionString);
            conn.Open();

            using var cmd = new NpgsqlCommand(query, conn);

            foreach (var p in parametros)
                cmd.Parameters.AddWithValue(p.Key, p.Value);

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                lista.Add(map(reader));

            return lista;
        }
    }
}
