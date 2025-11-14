using MySql.Data.MySqlClient;

namespace W3_REST_API {
    public class DatabaseCreator {
        public DatabaseCreator() {
        
        }
        public int createDatabase(String dataBaseName, DatabaseConnector databaseConnector) {
            MySqlCommand command = new MySqlCommand();
            command.Connection = databaseConnector.connection;
            command.CommandText = $"CREATE DATABASE IF NOT EXISTS {dataBaseName};";

            int num = command.ExecuteNonQuery();

            databaseConnector.connection.Close();
            databaseConnector.DatabaseName = dataBaseName;
            databaseConnector.connection.Open();

            return num;
        }
    }
}
