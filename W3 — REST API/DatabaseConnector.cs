using MySql.Data;
using MySql.Data.MySqlClient;
using System.Data;

namespace W3_REST_API {
    public class DatabaseConnector {
        public MySqlConnection connection;

        public String Server { get; set; } = "";
        private String _databaseName = "";
        public String DatabaseName { get { return _databaseName; } set { _databaseName = value; connection.ConnectionString = $"server={Server};uid={Username};pwd={Password};database={DatabaseName}"; } }
        public String Username { get; set; } = "";
        public String Password { get; set; } = "";
        //public String TableName { get; set; }

        /// <summary>
        /// Create new databaseConnector object. 
        /// Consider using overload constructor with table name.
        /// </summary>
        public DatabaseConnector() {
        }

        /// <summary>
        /// Create new DatabaseConnector object with connection to given table.
        /// </summary>
        /// <param name="tableName">Name of table as it exists in database. 
        /// Typically NOT case sentitive.</param>
        /*public databaseConnector(String tableName) {
            this.TableName = tableName;
        }*/

        /// <summary>
        /// Statically form connection to MySQL database. 
        /// All instances of this class use same database connection.
        /// </summary>
        public void connect() {
            connection = new MySqlConnection();
            
            string connectionString = $"server={Server};uid={Username};pwd={Password}" +
                /*$";database={DatabaseName}" +*/
                $"";
            connection.ConnectionString = connectionString;
            Console.WriteLine("DEBUG: " + connectionString);
            Console.WriteLine("DEBUG: " + connection.ConnectionString);
            connection.Open();
        }
    }
}
