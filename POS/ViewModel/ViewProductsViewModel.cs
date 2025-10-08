using CommunityToolkit.Mvvm.ComponentModel;
using POS.View;
using POS_Application.Services;
using POS_DataAccess.Tables;
using POS_Domain.Interfaces.Service;
using POS_Domain.Interfaces.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Documents;
using POS_DataAccess.Models;

namespace POS.ViewModel
{
    public partial class ViewProductsViewModel : ObservableObject, IViewProductViewModel
    {
        readonly IViewProductService AddproductService;
        readonly IAddprouctService productservice;
        readonly IAddMainDepService MainDepartService;
       // readonly ILoginService loginService;

        [ObservableProperty]
        ObservableCollection<PosModel> _Datas;

        [ObservableProperty]
        PosModel _Posmodel;

        public ViewProductsViewModel(IViewProductService service, IAddprouctService product, IAddMainDepService main)
        {

            AddproductService = service;
            productservice = product;
            MainDepartService = main;
          


            GetProduct();
            Referesh += OnRefereshMethod;

        }

        public static Action Referesh;
        public void OnRefereshMethod()
        {
            GetProduct();
        }

        public async void GetProduct()
        {
            IEnumerable<PosModel> productData = await AddproductService.GetProductData();
            Datas = new ObservableCollection<PosModel>(productData);
        }

        [RelayCommand]
        public void ADDnew(object obj)
        {
            AddProduct addProduct = new AddProduct();
            addProduct.DataContext = new addproductViewModel(productservice, MainDepartService, Posmodel);
            addProduct.ShowDialog();
        }

        [RelayCommand]
        public void ProductEdit(object obj)
        {
            PosModel posModel = (PosModel)obj;
            //tblItems table = (tblItems)obj;
            AddProduct product = new AddProduct();
            product.DataContext = new addproductViewModel(productservice, MainDepartService, posModel);
            product.ShowDialog();
            ViewProductsViewModel.Referesh.Invoke();
        }

        [RelayCommand]
        public void Delete(object obj)
        {
            PosModel posModel = (PosModel)obj;


            if (MessageBox.Show("Do you want to Delete ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                productservice.DeleteProduct(posModel.ItemId);
                // productservice.DeleteProduct(table.ProductId); 
                // MessageBox.Show("Successfully deleted");
                // close.Invoke();
                ViewProductsViewModel.Referesh.Invoke();
            }
        }

        public static Action Close;

        [RelayCommand]
        public void Logout()
        {
            if (MessageBox.Show("Do you want to Log out  ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {

                      Environment.Exit(0);
               // Login log = new Login();
                //log.DataContext = new LoginViewModel(loginService);

            }
        }
    }
}


        //public static Action closee;       

        //[RelayCommand]
        //public void Closee(object obj)
        //{
        //    closee.Invoke();
        //}







        //public static Action exitt;    
        //[RelayCommand]
        //public void Exitt(object obj)
        //{

        //    if (MessageBox.Show("Do you want to Log out ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //    {
        //        exitt.Invoke();
        //    }



        //}
        //public static Action close;

        //[RelayCommand]
        //public void Close(object obj)
        //{
        //    if (MessageBox.Show("Do you want to Log out ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //    {
        //  