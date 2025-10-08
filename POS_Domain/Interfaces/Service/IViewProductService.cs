using POS_DataAccess;
using POS_DataAccess.Models;
using POS_DataAccess.Tables;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Domain.Interfaces.Service
{
    public interface IViewProductService
    {
        Task<IEnumerable<PosModel>> GetProductData();

        public IEnumerable<PosModel> LoadData();
         

    }
}
