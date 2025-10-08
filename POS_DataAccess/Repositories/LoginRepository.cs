using Dapper;
using POS_DataAccess.Tables;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Repositories
{
    public class LoginRepository 
    {
        SqlConnection connection = new SqlConnection(ConnectionString.connectionString);

        public List<Logintable> GetUsers()
        {
            var users = connection.Query<Logintable>("Select * from Logintable").ToList();
            return users;

        }
    }
}

