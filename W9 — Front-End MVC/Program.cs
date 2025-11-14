using W3_REST_API;

namespace W9_Front_End_MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            loadAllData();  //  Read from CSV, make database, load into database


            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }

        private static void loadAllData() {
            List<CerealItem> cerealItems = CSVReader.Readrows();

            DatabaseConnector databaseConnector = new DatabaseConnector();
            databaseConnector.Server = "localhost";
            databaseConnector.Username = "root";
            databaseConnector.Password = "12345";

            DatabaseHandler databaseHandler = new DatabaseHandler(databaseConnector);
            String dataBaseName = "cereal";
            int num = databaseHandler.createDatabase(dataBaseName);
            Console.WriteLine(num);
            String tableName = "products";
            num = databaseHandler.CreateTable(tableName);
            Console.WriteLine(num);

            foreach (CerealItem cerealItem in cerealItems) {
                databaseHandler.createNewEntry(tableName, cerealItem);
            }

            databaseConnector.connection.Close();
        }
    }
}
