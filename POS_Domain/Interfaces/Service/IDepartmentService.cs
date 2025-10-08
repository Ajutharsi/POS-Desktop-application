using POS_DataAccess.Models;
using POS_DataAccess.Tables;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Domain.Interfaces.Service
{
    public interface IDepartmentService
    {
        ObservableCollection<PosModel> GetSubDepartment(int id);
        

    }
}
