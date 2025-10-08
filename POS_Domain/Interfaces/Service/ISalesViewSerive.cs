using POS_DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_Domain.Interfaces.Service
{
    public interface ISalesViewSerive
    {
        Task<IEnumerable<PosModel>> GetItems();

        int GetQuantity(int itemid);
        void AddSalesintosalesTable(ObservableCollection<PosModel> pos, bool samesales);

        void updateAfterSales(int qty, int itemid);

        void InsertDataIntoTblsalesPayment(ObservableCollection<PosModel> pos, int qty, decimal total, DateTime salesdate, string Pamentname);

        IEnumerable<PosModel> LoadSalesData();



    }
}
