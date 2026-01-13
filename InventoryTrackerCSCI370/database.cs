using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace InventoryTrackerCSCI370
{
    class database
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                @"Data Source=.\SQLEXPRESS;Initial Catalog=InventoryTrackerDB;Integrated Security=True"
            );
        }
    }
}
