using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS_Application.Services;
using POS_DataAccess.Models;
using POS_Domain.Interfaces.Service;
using POS_Domain.Interfaces.ViewModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace POS.ViewModel
{
    public partial class PaymentViewModel: ObservableObject, IPaymentViewModel
    {
        readonly IPaymentService paymentService;
       // readonly ISalesViewSerive salesViewSerive; 

        [ObservableProperty]
        int _ItemId;

        [ObservableProperty]
        string _ItemName;

        [ObservableProperty]
        int _Barcode;

        [ObservableProperty]
        string _MainDepartment;

        [ObservableProperty]
        string _SupDepartment;

        [ObservableProperty]
        decimal _Unitprice;

        [ObservableProperty]
        ObservableCollection<PosModel> _Datas;

        public PaymentViewModel(IPaymentService pay)
        {
            paymentService = pay;
           // salesViewSerive = sale;

            GetData();
        }

      
        public async void GetData() 
        {
            IEnumerable<PosModel> Salesdata = await paymentService.GetDatas();
            Datas = new ObservableCollection<PosModel>(Salesdata);
        }

        public static Action Close;

        [RelayCommand]
        public void Logout()
        {
            if (MessageBox.Show("Do you want to Log out  ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {

                Environment.Exit(0);

            }
        }



    }
}
