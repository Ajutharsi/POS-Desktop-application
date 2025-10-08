using CommunityToolkit.Mvvm.ComponentModel;
using Dapper;
using POS_DataAccess.Models;
using POS_DataAccess.Tables;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace POS_DataAccess.Repositories
{
    public partial class SalesRepository : ObservableObject
    {
        SqlConnection connection = new SqlConnection(ConnectionString.connectionString);

        //public Task<IEnumerable<PosModel>> GetData()
        //{
        //    var users = connection.Query<PosModel>("select it.ItemId ,   it.ItemName ,ba.Barcode ,  it.Unitprice , sa.SoldQty, sa.Salesid" 
        //        from tblSales it  join tblSalesPayments st  " +
        //        " on it.ItemId = st.Itemid   join tblBarcodes ba on ba.Itemid = it.ItemId  join " +
        //        "tblSupDepartment sub on sub.SubDepId = it.SubDepartmentId join " +
        //        "tblMainDepartment ma on ma.MainDepId = sub.SubDepId  ");
        //    return Task.FromResult(users);
        //}


        public Task<IEnumerable<PosModel>> GetItems()
        {
            var users = connection.Query<PosModel>("select ItemId ,ItemName , Unitprice from tblItems");
            return Task.FromResult(users);
        }

        public int GetQuantity(int itemid)
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                int Id = con.Query<int>($"select Quantity from tblStocks where Itemid = {itemid}").FirstOrDefault();
                return Id;
            }

        }

        public void UpdateAfterSales(int qty, int itemid)
        {
            using (var connection = new SqlConnection(ConnectionString.connectionString))
            {
                connection.Query($"Update tblStocks set Quantity = {qty} where Itemid = {itemid}");
            }
        }

        [ObservableProperty]
        int _SalesId;

        //public void AddSalesintosalesTable(ObservableCollection<PosModel> item , bool sameSales)
        //{

        //    if (sameSales != true )
        //    {
        //        SalesId =  GetMaxSalesId();
        //    }
        //    using (var con = new SqlConnection(ConnectionString.connectionString))
        //    {
        //        foreach (var pos in item)
        //        {
        //           var id =   GetMaxId();
        //            var query = con.Query<tblItems>($"insert into  tblSales values ( {id} ,  {SalesId} , '{pos.ItemId}' ," +
        //           $" '{pos.ItemName}', {pos.Unitprice} , {pos.ItemQuantity} , {pos.Total} ,  '{DateTime.Now}')");
        //        }
        //    }

        //}


        public int GetMaxSalesId()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {

                //con.Open();
                int id = con.Query<int>($"select Max(Salesid) from tblSales").FirstOrDefault() + 1;
                return id;
            }

        }
        public int GetMaxsalesPaymenId()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {

                //con.Open();
                int id = con.Query<int>($"select MAX(PaymentId)  from tblSalesPayments").FirstOrDefault() + 1;
                return id;
            }

        }

        // 
        public int GetMaxsalesId()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {

                //con.Open();
                int id = con.Query<int>($"select  max(Salesid) from tblSalesPayments").FirstOrDefault() + 1;
                return id;
            }

        }


        // get sales id

        public int GetsalesId()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {

                //con.Open();
                int id = con.Query<int>($"select  max(Salesid) from tblSalesPayments").FirstOrDefault();
                return id;
            }

        }




        // get Barcode Number
        public int GetbarcodeNumberNumber(int itemid)
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {

                //con.Open();
                int id = con.Query<int>($"select  Barcode from tblBarcodes where ItemId = {itemid}").FirstOrDefault();
                return id;
            }

        }
        [ObservableProperty]
        int _Salesid;

        // insert table salesPayments table

        public void InsertDataIntoTblsalesPayment(ObservableCollection<PosModel> pos, int qty, decimal total, DateTime salesdate, string paymentName)
        {

            using (var con = new SqlConnection(ConnectionString.connectionString))
            {


                Salesid = GetMaxsalesId();


                foreach (var item in pos)
                {
                    int paymentId = GetMaxsalesPaymenId();

                    int barcode = GetbarcodeNumberNumber(item.ItemId);
                    var query = con.Query<PosModel>(
                        "INSERT INTO tblSalesPayments VALUES " +
                        "(@PaymentId, @ItemId, @ItemName, @UnitPrice, @Barcode, @Qty, @Total, @SalesId, @PaymentName, @DateTime)",
                        new
                        {
                            PaymentId = paymentId,
                            item.ItemId,
                            item.ItemName,
                            item.Unitprice,
                            Barcode = barcode,
                            Qty = item.ItemQuantity,
                            Total = total,
                            SalesId = Salesid,
                            PaymentName = paymentName,
                            DateTime = DateTime.Now
                        });

                }
            }


        }

        public IEnumerable<PosModel> LoadSalesdata()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                var query = con.Query<PosModel>("select  Top 9  * from tblSalesPayments").ToList();
                return query;
            }
            
        }
    }

}

