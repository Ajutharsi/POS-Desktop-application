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
    public interface IAddprouctService
    {
        int GetMaxProductId();

        // void AddProduct(int id , string name , double price , int qty);
        // void UpdateProduct(int id, string name, double price, int qty);

        void DeleteProduct(int itemid);

        ObservableCollection<PosModel> GetMainDepartment();

        ObservableCollection<tblSupDepartment> GetSubDepartment();

        void AddItem(string name, int qty, int barcode, decimal price, string main, string sub);
        void UpdateProduct(int itemid, string name, int qty, int barcode, decimal price, string main, string sub);



       

        IEnumerable<tblItems> CheckProductAlreadyAdd(string Itemname);

        IEnumerable<tblBarcodes> CheckBarcodeAlreadyAdd(int Barcode);
    }
}