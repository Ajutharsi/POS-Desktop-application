using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS.View;
using POS_Application.Services;
using POS_DataAccess.Models;
using POS_DataAccess.Tables;
using POS_Domain.Interfaces.Service;
using POS_Domain.Interfaces.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;         
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace POS.ViewModel
{
    public partial class SalesViewViewModel : ObservableObject, ISalesViewViewModel
    {
        readonly ISalesViewSerive salesViewSerive;


        [ObservableProperty]
        string _CurrentTime;

        [ObservableProperty]
        ObservableCollection<PosModel> _Collection;

        [ObservableProperty]
        ObservableCollection<PosModel> _SalesCollection;



        [ObservableProperty]
        int _SalesCount;

        [ObservableProperty]
        Visibility _PaymentVisible = Visibility.Visible;

        [ObservableProperty]
        Visibility _CountAndToalVisible = Visibility.Collapsed;

        [ObservableProperty]
        decimal _SalesAmount;

        [ObservableProperty]
        decimal _Balance;

        [ObservableProperty]
        decimal _UserPayment;

        [ObservableProperty]
        bool _SameSalesId = false;

        [ObservableProperty]
        PosModel _Posmodel = new PosModel();

        [ObservableProperty]
        Visibility _HidePayments = Visibility.Collapsed;

        [ObservableProperty]
        Visibility _HideGetAmount = Visibility.Collapsed;



        public SalesViewViewModel(ISalesViewSerive salesView)
        {
            Collection = new ObservableCollection<PosModel>();
            SalesCollection = new ObservableCollection<PosModel>();
            salesViewSerive = salesView;

            System.Windows.Threading.DispatcherTimer Timer = new System.Windows.Threading.DispatcherTimer();
            Timer.Tick += new EventHandler(Timer_Click);
            Timer.Interval = new TimeSpan(0, 0, 0);
            Timer.Start();
            ItemsView();

        }

        public void Timer_Click(object sender, EventArgs e)
        {
            DateTime d;
            d = DateTime.Now;
            CurrentTime = $"{d:yyyy-MM-dd} {d.Hour:00}:{d.Minute:00}:{d.Second:00}";
        }

        public async void ItemsView()
        {
            IEnumerable<PosModel> productData = await salesViewSerive.GetItems();
            Collection = new ObservableCollection<PosModel>(productData);
        }

        [RelayCommand]
        public void AddSales(object obj)
        {
            PosModel pos = (PosModel)obj;
            int qty = salesViewSerive.GetQuantity(pos.ItemId);

            PosModel posmodel = new PosModel
            {
                ItemId = pos.ItemId,
                ItemName = pos.ItemName,
                Total = pos.Unitprice,
                Unitprice = pos.Unitprice,
                ItemQuantity = 1,

            };           

            if (SalesCollection.Any(Qty => Qty.Quantity < qty) || SalesCollection.Count == 0)
            {
                if (!SalesCollection.Any(purchase => purchase.ItemName == pos.ItemName))
                {
                    SalesCollection.Add(posmodel);
                }
            }

            if (SalesCollection.Count > 0)
            {
                HidePayments = Visibility.Visible;
            }


        }

        [RelayCommand]
        public void SalesRemove(object obj)
        {
            if (MessageBox.Show("Do you want Cancel This Sales ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var Product = (PosModel)obj;
                SalesCollection.Remove(Product);
                if (SalesCollection.Count <= 0)
                {
                    HidePayments = Visibility.Collapsed;
                }
            }
        }

        [RelayCommand]
        public void DecrementQty(object obj)
        {
            var a = (PosModel)obj;
            if (a != null)
            {
                if (a.ItemQuantity > 1)
                {
                    a.ItemQuantity--;
                    a.Total = a.Unitprice * a.ItemQuantity;
                    SalesCount = SalesCollection.Sum(item => item.ItemQuantity);
                    SalesAmount = SalesCollection.Sum(i => i.Total);
                }
            }
        }

        [RelayCommand]
        public void IncrementQty(object obj)
        {

            var purches = (PosModel)obj;
            if (purches != null)
            {
                int qty = salesViewSerive.GetQuantity(purches.ItemId);  
                if (qty > purches.ItemQuantity)
                {
                    purches.ItemQuantity++;
                    purches.Total = purches.Unitprice * purches.ItemQuantity;
                    SalesCount = SalesCollection.Sum(item => item.ItemQuantity);
                    SalesAmount = SalesCollection.Sum(i => i.Total);
                }
                else
                {
                    MessageBox.Show("Product Quantity isn't Stock");
                    return;
                }
            }
        }

       

        partial void OnUserPaymentChanging(decimal value)
        {
            Balance = (value - SalesAmount);
        }

        [RelayCommand]
        public void Clear()
        {
            if (MessageBox.Show("Do you want clear  Sales ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                SalesCollection.Clear();
                SalesCount = 0;
                SalesAmount = 0;
                Balance = 0;
                UserPayment = 0;
                CountAndToalVisible = Visibility.Collapsed;
                PaymentVisible = Visibility.Visible;

            }
        }

        [RelayCommand]
        public void CustomerPayment()
        {
            HideBillPrintButton = Visibility.Visible;
            IsenableokButton = false;
            SalesCount = SalesCollection.Sum(item => item.ItemQuantity);
            SalesAmount = SalesCollection.Sum(i => i.Total);
            salesViewSerive.InsertDataIntoTblsalesPayment(SalesCollection, SalesCount, SalesAmount, DateTime.Now, PaymentName);

            //var cc = SalesCollection.Select(x => x.ItemId);
           // var vv = SalesCollection.Select(x => x.ItemQuantity);
            foreach (var item in SalesCollection) 
            {
               int TotalQuantity =  salesViewSerive.GetQuantity(item.ItemId);
                var updaetqty = (TotalQuantity - item.ItemQuantity);
                
                salesViewSerive.updateAfterSales(updaetqty , item.ItemId);

            }

            SampleSalesCollection = new ObservableCollection<PosModel>(SalesCollection);
        }
        [ObservableProperty]
        decimal _CustomPayment;
        

        [ObservableProperty]
        ObservableCollection<PosModel> _SampleSalesCollection = new ObservableCollection<PosModel>();

        [ObservableProperty]
        Visibility _HideBillPrintButton = Visibility.Collapsed;

        [ObservableProperty]
        bool _IsenableokButton = true;


        [ObservableProperty]
        string _PaymentName;

        [RelayCommand]
        public void ClickPayment(object obj)
        {
            PaymentName = obj.ToString();
            if (PaymentName != null)
            {
                HideGetAmount = Visibility.Visible;
                HidePayments = Visibility.Collapsed;

            }


        }


        // Bill 
        [RelayCommand]
        public void PrintBill()
        {
            SalesCollection.Clear();
            PaymentType pay = new PaymentType();
            pay.DataContext = new PaymenttypeViewMode(SampleSalesCollection, CustomPayment);
            pay.ShowDialog();

            HidePayments = Visibility.Collapsed;
            HideGetAmount = Visibility.Collapsed;
            HideBillPrintButton = Visibility.Collapsed;
            IsenableokButton = true;
            CustomPayment = 0;



        }


    }
}
