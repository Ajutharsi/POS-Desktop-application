using Dapper;
using POS_DataAccess.Models;
using POS_DataAccess.Tables;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Repositories
{
    public class AddMainDepRepository
    {
        int MainId = 0;
        public void AddMainDep(string MainDepartment, decimal margin, bool status)
        {
            int MainDepId = GetMainDepId();


            using (var con = new SqlConnection(ConnectionString.connectionString))
            {

                var query = con.Query<tblMainDepartment>($"insert into  tblMainDepartment values ( {MainDepId}  ,  '{MainDepartment}' , {margin} ,  {(status ? 1 : 0)})");


            }
        }
        public int GetMainDepId()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                int query = con.Query<int>($"select MAX(MainDepId) from tblMainDepartment").FirstOrDefault() + 1;
                return query;

            }
        }


        public int GtMainIdfromDepartment(string name)
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                int query = con.Query<int>($"select MainDepId from tblMainDepartment where MainDepartment  = '{name}'").FirstOrDefault();
                return query;

            }
        }

        public void AddSupDep(string SubDepartment, string main, bool status, decimal vat)
        {
            int SupDepId = GetSupDepId();

            int id = GtMainIdfromDepartment(main);

            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                var query = con.Query<PosModel>($"insert into  tblSupDepartment values ( {SupDepId} ,'{SubDepartment}' , {id}, {(status ? 1 : 0)} , {vat})");

            }
        }
        public int GetSupDepId()
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                int query = con.Query<int>($"select MAX(SubDepId) from tblSupDepartment").FirstOrDefault() + 1;
                return query;

            }
        }

        public void DeleteDep(int MainDepId)
        {
            using (var connection = new SqlConnection(ConnectionString.connectionString))
            {
                var collection = CheckSubdepartmenttable(MainDepId);
                connection.Open();
                try
                {
                    if (collection == null)
                    {
                        connection.Query($"DELETE FROM  tblMainDepartment WHERE MainDepId ={MainDepId}");

                    }
                    

                }
                catch (Exception ex) { }


            }
        }

        public IEnumerable<PosModel> CheckSubdepartmenttable(int maindepid)
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                //con.Open();
                var query = con.Query<PosModel>($"select *  from  tblSupDepartment where MainDepId = {maindepid} ");
                return query;

            }
        }

        public void DeleteSubDep(int SubDepId)
        {
            using (var connection = new SqlConnection(ConnectionString.connectionString))
            {

                connection.Open();
                connection.Query($"DELETE FROM  tblSupDepartment WHERE SubDepId ={SubDepId}");
                //connection.Query($"DELETE FROM tblSupDepartment WHERE MainDepId ={MainDepId}");

            }
        }


        public IEnumerable<PosModel> GetSubDepartmentDatas(int id)
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {

                var query = con.Query<PosModel>($" select * from tblSupDepartment where MainDepId = {id}").ToList();

                return query;


            }
        }





        public void UpdateMainDep(int maindeptid, string MainDepartment, decimal margin, bool status)
        {


            using (var con = new SqlConnection(ConnectionString.connectionString))
            {

                var query = con.Query<tblMainDepartment>($"update tblMainDepartment set MainDepartment ='{MainDepartment}' , RequiredMargin={margin}, Status= {(status ? 1 : 0)} where MainDepId={maindeptid}");


            }


        }

        public void UpdateSubDep(int SubDepId, string SupDepartment, bool SubStatus, decimal VatPercentage)
        {
            using (var con = new SqlConnection(ConnectionString.connectionString))
            {
                var query = con.Query<tblSupDepartment>($"update tblSupDepartment set SupDepartment='{SupDepartment}',SubStatus={(SubStatus ? 1 : 0)} ,VatPercentage={VatPercentage} where SubDepId={SubDepId}");
            }
        }
    }
}

