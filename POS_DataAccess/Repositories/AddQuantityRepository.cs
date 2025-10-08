using Dapper;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace POS_DataAccess.Repositories
{
    public class AddQuantityRepository
    {
        public void UpdateQuantity(int qty , int itemid)
        {
            int itemqty =  getQuantity(itemid);
            int TotalQty = (itemqty + qty);

            using (var connection = new SqlConnection(ConnectionString.connectionString))
            {
                connection.Query($"Update tblStocks set Quantity = {TotalQty} where Itemid = {itemid}");
            }
        }
        public int getQuantity(int itemid)
        {
            using (var connection = new SqlConnection(ConnectionString.connectionString))
            {
                var result = connection.Query($"SELECT Quantity FROM tblStocks WHERE Itemid = {itemid}").FirstOrDefault();

                int qty = result != null ? Convert.ToInt32(result.Quantity) : 0;
                return qty;
            }
            
        }
    }
}
