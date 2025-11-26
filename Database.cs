using MySql.Data.MySqlClient;

namespace ProjectTugasAkhir
{
    public class Database
    {
        public static MySqlConnection GetConnection()
        {
            string connectionString = "server=localhost;database=library_app;uid=root;pwd=;";
            MySqlConnection conn = new MySqlConnection(connectionString);

            return conn;
        }
    }
}
