using Dapper;
using POS_DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Repositories
{
   public class DepartmentRepository
    {
        SqlConnection connection = new SqlConnection(ConnectionString.connectionString);
        public ObservableCollection<PosModel> GesubDepartment(int id)
        {
            var depList = connection.Query<PosModel>($"select SubDepartment from tblSupDepartment where MainDepartmentId = {id}").ToList();
            var depCollection = new ObservableCollection<PosModel>(depList);
            return depCollection;
        }
    }
}
