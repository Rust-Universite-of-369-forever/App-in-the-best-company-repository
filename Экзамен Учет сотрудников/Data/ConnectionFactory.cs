using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace Экзамен_Учет_сотрудников.Data
{
    public class ConnectionFactory
    {
        public static IDbConnection CreateConnection(string connectionName = "CompanyDB")
        {
            try
            {
                string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CompanyDB;Integrated Security=True";
                return new SqlConnection(connectionString);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}",
                              "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }

        public static List<string> GetAvailableProviders()
        {
            return new List<string> { "System.Data.SqlClient" };
        }
    }
}
