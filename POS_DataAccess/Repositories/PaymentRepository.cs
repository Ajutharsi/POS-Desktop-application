using CommunityToolkit.Mvvm.ComponentModel;
using Dapper;
using POS_DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Repositories
{
    public partial class PaymentRepository : ObservableObject
    {
        SqlConnection connection = new SqlConnection(ConnectionString.connectionString);

        public Task<IEnumerable<PosModel>> GetDatas()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                var query = con.Query<PosModel>("select * from tblSalesPayments");
                return Task.FromResult(query);
            }
        }
    }
}
