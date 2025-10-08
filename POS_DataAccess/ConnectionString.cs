using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess
{
    public static class ConnectionString
    {
        public static string connectionString = "Server=DESKTOP-OL4BGLG\\OYSSQLSERVER" +
                                    "Database=POS " +
                                    ";user id=sa;" +
                                    "pwd=Manager@23;" +
                                    "Trusted_Connection=false;" +
                                    "MultipleActiveResultSets=true;" +
                                    "TrustServerCertificate=True";
    }
}

