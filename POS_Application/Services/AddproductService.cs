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
    public class AddproductService : IAddprouctService
    {
        readonly AddproductRepository repository;


        public AddproductService(AddproductRepository AddproductRepository)
        {
            repository = AddproductRepository;
        }

        //public void AddProduct(int id, string name, double price, int qty)
        //{
        //     repository.AddProduct(id,name, price , qty);
        //}
        //public void UpdateProduct(int id, string name, double price, int qty)
        //{
        //    repository.UpdateProduct(id, name, price, qty);
        //}
        public void DeleteProduct(int itemid)
        {
            repository.DeleteProduct(itemid);
        }


        public int GetMaxProductId()
        {
            return repository.GetMaxID();
        }

        public ObservableCollection<PosModel> GetMainDepartment()
        {
            return repository.GetMainDepartment();
        }

        public ObservableCollection<tblSupDepartment> GetSubDepartment()
        {
            return repository.GetSubDepartment();
        }

        public void AddItem(string name, int qty, int barcode, decimal price, string main, string sub)
        {
            repository.AddItem(name, qty, barcode, price, main, sub);
        }




        public void UpdateProduct(int itemid, string name, int qty, int barcode, decimal price, string main, string sub)
        {
            repository.UpdateProduct(itemid, name, qty, barcode, price, main, sub);
        }





        public IEnumerable<tblItems> CheckProductAlreadyAdd(string ItemName)
        {
            return repository.CheckProductAlreadyAdd(ItemName);
        }

        public void DeleteDep(int MainDepId)
        {
            repository.DeleteProduct(MainDepId);

        }

        public IEnumerable<tblBarcodes> CheckBarcodeAlreadyAdd(int Barcode)
        {
            return repository.CheckBarcodeAlreadyAdd(Barcode);
        }

       
    }
}
