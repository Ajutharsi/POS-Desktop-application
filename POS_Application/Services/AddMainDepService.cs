using POS_DataAccess.Models;
using POS_DataAccess.Repositories;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace POS_Application.Services
{
    public class AddMainDepService : IAddMainDepService
    {
        readonly AddMainDepRepository repository;
        public AddMainDepService(AddMainDepRepository res)
        {
            repository = res;
        }



        public void AddMainDep(string MainDepartment, decimal margin, bool status)
        {
            repository.AddMainDep(MainDepartment, margin, status);
        }

        public void AddSupDep(string SubDepartment, string main, bool status, decimal vat)
        {
            repository.AddSupDep(SubDepartment, main, status, vat);
        }

        public void DeleteProduct(int MainDepId)
        {
            repository.DeleteDep(MainDepId); 
        }

        public void DeleteSubDep(int SubDepId)
        {
            repository.DeleteSubDep(SubDepId);
        }
        public void UpdateSubDep(int SubDepId, string SupDepartment, bool SubStatus, decimal VatPercentage)
        {
            repository.UpdateSubDep(SubDepId, SupDepartment, SubStatus, VatPercentage);
        }
            public IEnumerable<PosModel> GetSubDepartmentDatas(int id)
        {
            return repository.GetSubDepartmentDatas(id);
        }

        //public void UpdateProduct(int MainDepId, string MainDepartment, string SupDepartment)
        //{
        //    repository.UpdateProduct(MainDepId, MainDepartment, SupDepartment);
        //}

        public void UpdateMainDep(int maindeptid, string MainDepartment, decimal margin, bool status)
        {
            repository.UpdateMainDep(maindeptid, MainDepartment, margin, status);
        }

       
    }

}
