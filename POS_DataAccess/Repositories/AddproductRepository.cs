using Dapper;
using POS_DataAccess.Models;
using POS_DataAccess.Tables;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace POS_DataAccess.Repositories
{
    public class AddproductRepository
    {

        SqlConnection connection = new SqlConnection(ConnectionString.connectionString);

        public Task<IEnumerable<PosModel>> GetProducts()
        {
            var users = connection.Query<PosModel>("select it.ItemId ,   it.ItemName ,ba.Barcode ,  it.Unitprice ," +
                " st.Quantity , sub.SupDepartment , ma.MainDepartment  from tblItems it  join tblStocks st  " +
                " on it.ItemId = st.Itemid   join tblBarcodes ba on ba.Itemid = it.ItemId  join " +
                "tblSupDepartment sub on sub.SubDepId = it.SubDepartmentId join " +
                "tblMainDepartment ma on ma.MainDepId = sub.SubDepId  ");
            return Task.FromResult(users);
        }


        public ObservableCollection<PosModel> GetMainDepartment()
        {
            var depList = connection.Query<PosModel>("select * from tblMainDepartment").ToList();
            var depCollection = new ObservableCollection<PosModel>(depList);
            return depCollection;
        }


        public ObservableCollection<tblSupDepartment> GetSubDepartment()
        {
            var List = connection.Query<tblSupDepartment>("select SupDepartment from tblSupDepartment").ToList();
            var Collection = new ObservableCollection<tblSupDepartment>(List);
            return Collection;
        }


        public void AddItem(string name, int qty, int barcode, decimal price, string main, string sub)
        {
            int itemid = GetItemId();
            int barcodeid = GetBarcodeId();
            int stockid = GetStockIdd();  
            var id = GetSubDepId(sub);

            // insert item table
            using (var con = new SqlConnection(ConnectionString.connectionString))                           
            {
                //con.Open();

                // var query = con.Query<tblItems>($"insert into  tblItems values ( {itemid} , '{name}' , {id} ,{price},'{DateTime.Now}')");
                var formattedDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                var query = "INSERT INTO tblItems VALUES (@ItemId, @ItemName, @SubDepartmentId, @Unitprice, @CreateDate)";

                var parameters = new
                {
                    ItemId = itemid,
                    ItemName = name,
                    SubDepartmentId = id,
                    Unitprice = price,
                    CreateDate = formattedDateTime
                };

                con.Query<tblItems>(query, parameters);










                var que = con.Query<tblBarcodes>($"insert into tblBarcodes values ({barcodeid} , {barcode} , {itemid} , '{name}')");

                var a = con.Query<tblStocks>($"insert into  tblStocks values ({stockid} , {itemid} , {qty})");
            }
        }



        public int GetSubDepId(string name)
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                int query = con.Query<int>($"select SubDepId from tblSupDepartment where SupDepartment = '{name}'").FirstOrDefault();
                return query;

            }
        }

        public int GetItemId()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                int Id = con.Query<int>("select  MAX(ItemId) from tblItems").FirstOrDefault() + 1;
                return Id;

            }
        }

        public int GetBarcodeId()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                int Id = con.Query<int>("select  MAX(Id) from tblBarcodes").FirstOrDefault() + 1;
                return Id;

            }
        }

        public int GetStockIdd()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                int Id = con.Query<int>("select  MAX(StockId) from tblStocks").FirstOrDefault() + 1;
                return Id;

            }
        }

        public int GetMaxID()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                int Id = con.Query<int>("select MAX(ProductId)from AddProductTable").FirstOrDefault() + 1;
                return Id;

            }
        }
   
        public void UpdateProduct(int itemid, string name, int qty, int barcode, decimal price, string main, string sub)
        {
            var id = GetSubDepId(sub);
            using (var connection = new SqlConnection(ConnectionString.connectionString))
            {

                connection.Query($"update tblItems set ItemName='{name}',  SubDepartmentId = {id},  Unitprice='{price}' where ItemId = {itemid}  ");
                connection.Query($" Update tblBarcodes set Barcode = {barcode} , BarcodeDescription = '{name}' where Itemid = {itemid}");
                connection.Query($"Update tblStocks set Quantity = {qty} where Itemid = {itemid}");
            }
        }
        public void DeleteProduct(int itemid)
        {
            using (var connection = new SqlConnection(ConnectionString.connectionString))
            {

                connection.Open();
                connection.Query($"DELETE FROM  tblStocks WHERE ItemId ={itemid}");
                connection.Query($"DELETE FROM tblBarcodes WHERE ItemId ={itemid}");
                connection.Query($"DELETE FROM tblItems WHERE ItemId   = {itemid}");



            }
        }


        public void upDateAfterSales(int qty ,int itemid)
        {

        }

        public IEnumerable<tblItems> CheckProductAlreadyAdd(string ItemName)
        {
            using (var connection = new SqlConnection(ConnectionString.connectionString))
            {
                connection.Open();
                var result = connection.Query<tblItems>($" select * from tblItems  where ItemName = '{ItemName}'");
                return result;
            }


        }
        public IEnumerable<tblBarcodes> CheckBarcodeAlreadyAdd(int Barcode)
        {
            using (var connection = new SqlConnection(ConnectionString.connectionString))
            {
                connection.Open();

                var result = connection.Query<tblBarcodes>($" select * from tblBarcodes where Barcode = '{Barcode}'");
                return result;
            }


        }



        public IEnumerable<PosModel> LoadData()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //var records = con.Query<PosModel>($"select *  from tblCity order by Population desc").ToArray();
                var users = connection.Query<PosModel>("select it.ItemId ,   it.ItemName ,ba.Barcode ,  it.Unitprice ," +
               " st.Quantity , sub.SupDepartment , ma.MainDepartment  from tblItems it  join tblStocks st  " +
               " on it.ItemId = st.Itemid   join tblBarcodes ba on ba.Itemid = it.ItemId  join " +
               "tblSupDepartment sub on sub.SubDepId = it.SubDepartmentId join " +
               "tblMainDepartment ma on ma.MainDepId = sub.SubDepId  ").ToArray();
                return users;
            }
        }
    }
}

      