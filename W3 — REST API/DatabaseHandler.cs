using Microsoft.CodeAnalysis.CSharp;

using MySql.Data.MySqlClient;

using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

using W3_REST_API;

namespace W3_REST_API {
    public class DatabaseHandler {
        private DatabaseCreator databaseCreator = new DatabaseCreator();
        private DatabaseConnector databaseConnector;

        public DatabaseHandler(DatabaseConnector databaseConnector) {
            this.databaseConnector = databaseConnector;
            databaseConnector.connect();
        }

        public int createDatabase(String dataBaseName) {
            int linesChanged = databaseCreator.createDatabase(dataBaseName, databaseConnector);
            return linesChanged;

            /*MySqlCommand command = new MySqlCommand();
            command.Connection = databaseConnector.connection;
            command.CommandText = $"CREATE DATABASE IF NOT EXISTS {dataBaseName};";

            int num = command.ExecuteNonQuery();

            databaseConnector.DatabaseName = dataBaseName;
            return num;*/
        }

        public int CreateTable(String tableName) {
            String queryString = $"CREATE TABLE IF NOT EXISTS {tableName} (" +
                "ID INT PRIMARY KEY AUTO_INCREMENT," +
                "name VARCHAR(255) NOT NULL UNIQUE," +
                "mfr VARCHAR(255)," +
                "type VARCHAR(255)," +
                "calories INT," +
                "protein INT," +
                "fat INT," +
                "sodium INT," +
                "fiber FLOAT," +
                "carbo FLOAT," +
                "sugars INT," +
                "potass INT," +
                "vitamins INT," +
                "shelf INT," +
                "weight FLOAT," +
                "cups FLOAT," +
                "rating VARCHAR(255));";

            MySqlCommand command = new MySqlCommand();
            command.Connection = databaseConnector.connection;
            command.CommandText = queryString;

            int num = command.ExecuteNonQuery();
            return num;
        }

        public MySqlDataReader readAllFromTable(String tableName) {
            String queryString = $"SELECT * FROM {tableName};";

            MySqlCommand command = new MySqlCommand();
            command.Connection = databaseConnector.connection;
            command.CommandText = queryString;

            MySqlDataReader sqlDataReader = command.ExecuteReader();
            return sqlDataReader;
        }

        public MySqlDataReader readById(String id, String tableName) {
            String queryString = $"SELECT * FROM {tableName} WHERE ID = {id};";

            MySqlCommand command = new MySqlCommand();
            command.Connection = databaseConnector.connection;
            command.CommandText = queryString;

            MySqlDataReader sqlDataReader = command.ExecuteReader();

            if (sqlDataReader.IsDBNull(0)) {
            }

            return sqlDataReader;
        }

        public MySqlDataReader readBySpecificField(String fieldName, String fieldValue, String tableName) {
            String queryString = $"SELECT * FROM {tableName} WHERE {fieldName} = {fieldValue};";

            MySqlCommand command = new MySqlCommand();
            command.Connection = databaseConnector.connection;
            command.CommandText = queryString;

            MySqlDataReader sqlDataReader = command.ExecuteReader();
            return sqlDataReader;
        }

        public int? createNewEntry<T>(String tableName, T entry) {
            PropertyInfo[] properties = typeof(T).GetProperties();
            //String queryString = $"INSERT INTO {tableName} () VALUES ();";

            MySqlCommand command = new MySqlCommand();
            command.Connection = databaseConnector.connection;
            //command.CommandText = queryString;

            String keysString = String.Empty;
            String keysStringWithAts = String.Empty;
            String? valuesString = String.Empty;
            foreach (PropertyInfo property in properties) {
                //  Reserve column name "id" for auto-increment
                if (!property.Name.ToLower().Equals("id")) {
                    //  Column name in database to be equal to property name
                    keysString += property.Name + ',';
                    keysStringWithAts += '@' + property.Name + ',';    //  <-- This isn't efficient!

                    //  Column value in database to be equal to property value. 
                    //  If string, wrap in single-quotes.
                    //  If entry is floating point number, ensure conversion is region agnostic so as to not break database.
                    //  If entry is null or property value is null, insert "NULL". 
                    if (entry != null && property.GetValue(entry, null) != null) {
                        if (property.PropertyType == typeof(string)) {
                            valuesString = property.GetValue(entry, null).ToString();
                        } else if (property.PropertyType == typeof(float) || property.PropertyType == typeof(double)) {
                            valuesString = Convert.ToString(property.GetValue(entry, null), 
                                CultureInfo.InvariantCulture.NumberFormat);
                        } else {
                            valuesString = property.GetValue(entry, null).ToString();
                        }
                    } else {
                        valuesString = "NULL";
                    }

                    command.Parameters.AddWithValue(property.Name, valuesString);
                }
            }

            keysString = keysString.Trim(',');
            keysStringWithAts = keysStringWithAts.Trim(',');

            String queryString = $"INSERT INTO {tableName} ({keysString}) VALUES ({keysStringWithAts})";
            command.CommandText = queryString;
            int num = -1;
            try {
                num = command.ExecuteNonQuery();
            } catch (MySqlException e) {
                Console.WriteLine(e.Message);
            }

            return num;
        }
    }
}
