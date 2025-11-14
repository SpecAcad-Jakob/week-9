using MySql.Data.MySqlClient;

using System.Data;

using W3_REST_API;

namespace W9_Front_End_MVC.Models {
    public class CerealModel {
        public List<CerealItem> cerealItems = new List<CerealItem>();

        public List<CerealItem> getCerealItems() {
            return cerealItems;
        }

        public CerealModel() {
            DatabaseConnector databaseConnector = new DatabaseConnector();
            databaseConnector.Server = "localhost";
            databaseConnector.Username = "root";
            databaseConnector.Password = "12345";

            DatabaseHandler databaseHandler = new DatabaseHandler(databaseConnector);
            String dataBaseName = "cereal";
            databaseHandler.createDatabase(dataBaseName);
            String tableName = "products";

            MySqlDataReader sqlDataReader = databaseHandler.readAllFromTable(tableName);
            try {
                while (sqlDataReader.Read()) {
                    cerealItems.Add(new CerealItem() {
                        name    = sqlDataReader.IsDBNull("name")    ? null : sqlDataReader.GetString("name"),
                        mfr     = sqlDataReader.IsDBNull("mfr")     ? null : sqlDataReader.GetString("mfr"),
                        type    = sqlDataReader.IsDBNull("type")    ? null : sqlDataReader.GetString("type"),
                        calories= sqlDataReader.IsDBNull("calories")? null : sqlDataReader.GetInt32("calories"),
                        protein = sqlDataReader.IsDBNull("protein") ? null : sqlDataReader.GetInt32("protein"),
                        fat     = sqlDataReader.IsDBNull("name")    ? null : sqlDataReader.GetInt32("fat"),
                        sodium  = sqlDataReader.IsDBNull("sodium")  ? null : sqlDataReader.GetInt32("sodium"),
                        fiber   = sqlDataReader.IsDBNull("fiber")   ? null : sqlDataReader.GetFloat("fiber"),
                        carbo   = sqlDataReader.IsDBNull("carbo")   ? null : sqlDataReader.GetFloat("carbo"),
                        sugars  = sqlDataReader.IsDBNull("sugars")  ? null : sqlDataReader.GetInt32("sugars"),
                        potass  = sqlDataReader.IsDBNull("potass")  ? null : sqlDataReader.GetInt32("potass"),
                        vitamins= sqlDataReader.IsDBNull("vitamins")? null : sqlDataReader.GetInt32("vitamins"),
                        shelf   = sqlDataReader.IsDBNull("shelf")   ? null : sqlDataReader.GetInt32("shelf"),
                        weight  = sqlDataReader.IsDBNull("weight")  ? null : sqlDataReader.GetFloat("weight"),
                        cups    = sqlDataReader.IsDBNull("cups")    ? null : sqlDataReader.GetFloat("cups"),
                        rating  = sqlDataReader.IsDBNull("rating")  ? null : sqlDataReader.GetString("rating"),
                    });
                }
            } finally {
                sqlDataReader.Close();
            }
        }
    }
}
