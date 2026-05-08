using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dbl_siswa
{
    internal class Koneksi
    {
        public static SqlConnection GetConnection()
        {
            SqlConnection conn = new SqlConnection
            (
                    "Data Source=.\\SQLEXPRESS;" +
                    "Initial Catalog=dbl_siswa;" +
                    "Integrated Security=True;" +
                    "TrustServerCertificate=True;"
             );
            return conn;
        }
    }
}
