using POS_DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Domain.Interfaces.Service
{
    public interface IviewStockService
    {
        Task<IEnumerable<PosModel>> GetStockDatas(int barcode);
    }
}
