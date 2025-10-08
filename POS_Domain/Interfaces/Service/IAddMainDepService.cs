using POS_DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace POS_Domain.Interfaces.Service
{
    public interface IAddMainDepService
    {
        void AddMainDep( string MainDepartment ,  decimal margin ,bool status);
        void AddSupDep(string SubDepartment ,string main , bool status , decimal vat);

        void DeleteProduct(int MainDepId);
        void DeleteSubDep(int SubDepId);

        void UpdateSubDep(int SubDepId, string SupDepartment, bool SubStatus, decimal VatPercentage);
        

            // void UpdateProduct(int MainDepId, string MainDepartment, string SupDepartment);

            public void UpdateMainDep( int maindeptid  , string MainDepartment, decimal margin, bool status);

         IEnumerable<PosModel> GetSubDepartmentDatas(int id);

        
        }
}
