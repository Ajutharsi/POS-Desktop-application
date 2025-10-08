using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS.View;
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
using System.Windows.Controls;

namespace POS.ViewModel
{
    public partial class ViewStockViewModel : ObservableObject, IstockViewModel
    {
        readonly IviewStockService stockService;
        readonly IAddQuantityService addQuantityService;

        [ObservableProperty]
        int _Barcode;

        [ObservableProperty]
        string _ItemName;

        [ObservableProperty]
        ObservableCollection<PosModel> _StockCollection;

        public ViewStockViewModel(IviewStockService service, IAddQuantityService qtyService)
        {
            stockService = service;
            addQuantityService = qtyService;

            //Load();
            Referesh += OnRefereshMethod;



        }
        public static Action Referesh;
        public void OnRefereshMethod() 
        {
            Load();


        }



        [RelayCommand]
        public void Filter()
        {
            Load();
        }

        public async void Load()
        {

            IEnumerable<PosModel> stock = await stockService.GetStockDatas(Barcode);
            StockCollection = new ObservableCollection<PosModel>(stock);

            //if (Barcode.ToString().All(sp => char.IsDigit(sp)) == false || Barcode <= 0)
            //{
            //    MessageBox.Show("Invalid Barcode");
            //    return;
            //}


            if (StockCollection.Count <= 0)
            {
                MessageBox.Show("No Data Available");
            }
            




        }

        [RelayCommand]
        public void AddQuantity(object obj)
        {

            PosModel model = (PosModel)obj;
            AddQuantity add = new AddQuantity();
            add.DataContext = new AddQuantityViewModel(model, addQuantityService);
            add.ShowDialog();
            ViewStockViewModel.Referesh.Invoke();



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

