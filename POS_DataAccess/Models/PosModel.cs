using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS_DataAccess.Models
{
    public class PosModel : ObservableObject
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public int SubDepartmentId { get; set; }
       // public decimal Unitprice { get; set; }

        public int Id { get; set; }
        public int Barcode { get; set; }
        public string MainDepartment { get; set; }
        public string BarcodeDescription { get; set; }

        public int StockId { get; set; }
        public int TotalSalesQty { get; set; }

        public string DataName { get;set; }

        public string SubDepStatus { get; set; }
       


        private int _ItemQuantity;

        public int ItemQuantity
        {
            get { return _ItemQuantity; }
            set { _ItemQuantity = value; OnPropertyChanged(); }
        }

        private decimal _Unitprice;

        public decimal Unitprice
        {
            get { return _Unitprice; }
            set { _Unitprice = value; OnPropertyChanged(); }

        }


        private decimal _Total;

        public decimal Total
        {
            get { return _Total; }
            set { _Total = value; OnPropertyChanged(); }
        }

        private int _soldqty;

        public int SoldQty
        {
            get { return _soldqty; }
            set { _soldqty = value; OnPropertyChanged(); } 
        }
        public DateTime CreateDate { get; set; }

        public int Quantity { get; set; }

        public int SubDepId { get; set; }
        public int MainDepId { get; set; }
        public string SupDepartment { get; set; }

        public decimal VatPercentage {  get; set; } 

        public bool SubStatus { get; set; }   




        public decimal RequiredMargin { get; set; } // maindepartment
        public bool Status { get; set; } // main department


        //public int ItemQuantity { get; set; }   

        // salespayments

        public int PaymentId { get; set; }
       
        public string PaymentType { get; set; }

        public DateTime SalesDate { get; set; }
        public int SalesId{ get; set; }
        public decimal Totalsales { get; set; }

        public int PaymentQty { get; set; } 


    }
}
