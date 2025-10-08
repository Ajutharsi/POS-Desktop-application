using POS_DataAccess.Models;
using POS_DataAccess.Repositories;
using POS_DataAccess.Tables;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        readonly DepartmentRepository repository;

        public DepartmentService(DepartmentRepository res)
        {
            repository = res; 
        }
        public ObservableCollection<PosModel> GetSubDepartment(int id)
        {
           return repository.GesubDepartment(id);
        }
    }
}
