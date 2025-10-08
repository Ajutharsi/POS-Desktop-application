using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS_DataAccess.Models;
using POS_Domain.Interfaces.Service;
using POS_Domain.Interfaces.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.ViewModel
{
    public partial class PaymenttypeViewMode : ObservableObject, IPaymentTypeViewModel
    {
        readonly IPaymentTypeService paymentTypeService;

        [ObservableProperty]
        ObservableCollection<PosModel> _Collection;

        [ObservableProperty]
        decimal _CustomerPayment;

        [ObservableProperty]
        decimal _TotalAmount;

        [ObservableProperty]
        decimal _Balance;

       

        public static string Payment;

        public PaymenttypeViewMode(ObservableCollection<PosModel> poscollection , decimal payment)
        {
            ViewDate = DateTime.Now;
            Collection = new ObservableCollection<PosModel>();
            Collection = new ObservableCollection<PosModel>(poscollection);
            CustomerPayment = payment;
            TotalAmount = Collection.Sum(x => x.Total);            
            Balance = CustomerPayment - TotalAmount;
        }

        [ObservableProperty]
        DateTime _ViewDate;

       



        //[RelayCommand]
        //public void PaymentType(object obj)
        //{
        //    string model = obj.ToString();
        //    PaymentTypes = model;
        //    close.Invoke();
        //}

        //[ObservableProperty]
        //string _PaymentTypes;

        public static Action close;

        [RelayCommand]
        public void WindowClose(object obj)
        {
            close.Invoke();
        }

    }
}
