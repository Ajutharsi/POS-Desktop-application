using POS_DataAccess.Models;
using POS_DataAccess.Repositories;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Application.Services
{
    public class PaymentService : IPaymentService
    {
        readonly PaymentRepository repository;
    
        public PaymentService(PaymentRepository rep)
        {
            repository = rep;  
        }

        public Task<IEnumerable<PosModel>> GetDatas()
        {
            return repository.GetDatas();   
        }
    }
}
