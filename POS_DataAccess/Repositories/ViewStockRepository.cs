using Dapper;
using POS_DataAccess.Models;
using POS_DataAccess.Tables;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Repositories
{
    public class ViewStockRepository
    {
        SqlConnection connection = new SqlConnection(ConnectionString.connectionString);
        public Task<IEnumerable<PosModel>> GetProducts(int barcode)
        {
            var data = connection.Query<PosModel>($"select it.ItemId , it.ItemName , ba.Barcode ,st.Quantity from tblBarcodes ba " +
                $" join tblItems it on it.ItemId = ba.ItemId join tblStocks st on st.Itemid = it.ItemId  where Barcode = {barcode}");
            return Task.FromResult(data);
        }
    }
}
