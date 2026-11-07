using Microsoft.Data.SqlClient;

namespace DAL
{
    public class DatabaseConnection
    {
        // Chuỗi kết nối trực tiếp vào LocalDB của Visual Studio
        // Không phụ thuộc vào SQL Server Management Studio
        private static readonly string ConnectionString = 
            @"Server=(localdb)\MSSQLLocalDB;Database=QuanLyStudio;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
