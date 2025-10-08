using POS_DataAccess.Models;
using POS_DataAccess.Repositories;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Application.Services
{
    public class SalesViewSerive : ISalesViewSerive
    {
        readonly SalesRepository Repository;
        public SalesViewSerive(SalesRepository salesRepository)
        {
            Repository = salesRepository;
        }
        public Task<IEnumerable<PosModel>> GetItems()
        {
            return Repository.GetItems();
        }

        public int GetQuantity(int itemid)
        {
            return Repository.GetQuantity(itemid);
        }
        public void AddSalesintosalesTable(ObservableCollection<PosModel> pos, bool sameservice)
        {
            //Repository.AddSalesintosalesTable(pos ,sameservice);
        }

        public void updateAfterSales(int qty , int itemid)
        {
            Repository.UpdateAfterSales(qty , itemid);
        }

        public void InsertDataIntoTblsalesPayment(ObservableCollection<PosModel> pos , int qty, decimal total, DateTime salesdate , string paymentname )
        {
            Repository.InsertDataIntoTblsalesPayment(pos,   qty,   total,   salesdate, paymentname);
        }

        public IEnumerable<PosModel> LoadSalesData()
        {
            return Repository.LoadSalesdata();
        }
    }
}
