using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieApp
{
	public class DataBase
	{
		public const string ConnectionString = "Server=localhost;port=3306;Database=movies;Uid=root;Pwd=;";
		public static List<Movies> LoadAllMovies()
		{
			string sql = "SELECT id, title, genre, duration, duration, release_date, director, oscar_winner FROM movies ORDER BY id";

			var connection = new MySqlConnection(ConnectionString);

			connection.Open();

			var cmd = new MySqlCommand(sql, connection);

			var reader = cmd.ExecuteReader();

			List<Movies> result = new List<Movies>();

			while (reader.Read())
			{
				int id = reader.GetInt32("id");
                string title = reader.GetString("title");
				string genre = reader.GetString("genre");
				int duration = reader.GetInt32("duration");
				DateTime releaseDate = reader.GetDateTime("release_date");
				string director = reader.GetString("director");
				bool oscarWinner = reader.GetBoolean("oscar_winner");

				result.Add(new Movies(id, title, genre, duration, releaseDate, director, oscarWinner));
			}

			return result;
		}

		public static bool DeleteMovie(int id)
		{
			string sql = "DELETE FROM movies WHERE id = @id";
			var connection = new MySqlConnection(ConnectionString);
			connection.Open();
			var cmd = new MySqlCommand(sql, connection);
			cmd.Parameters.AddWithValue("@id", id); 
            return cmd.ExecuteNonQuery() == 1;
		}

		public static bool UpdateOscarMovie(int id)
		{
            string sql = "UPDATE movies SET oscar_winner = NOT oscar_winner WHERE id = @id";
            var connection = new MySqlConnection(ConnectionString);
            connection.Open();
            var cmd = new MySqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() == 1;
        }
	}
}
