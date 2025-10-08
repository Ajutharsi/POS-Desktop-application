using POS_DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Domain.Interfaces.Service
{
   public interface IPaymentService
    {
        public Task<IEnumerable<PosModel>> GetDatas();
        
        //Task<IEnumerable<PosModel>> GetDatas();
    }
}
