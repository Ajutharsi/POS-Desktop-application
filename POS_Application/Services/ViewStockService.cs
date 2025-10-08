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
    public class ViewStockService : IviewStockService
    {
        readonly ViewStockRepository _viewStockRepository;
        public ViewStockService(ViewStockRepository service)
        {
            _viewStockRepository = service;  
        }
        public Task<IEnumerable<PosModel>> GetStockDatas(int barcode)
        {
           return _viewStockRepository.GetProducts(barcode);
        }
    }
}
