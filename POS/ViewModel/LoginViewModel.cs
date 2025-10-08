using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS.View;
using POS_Domain.Interfaces.Service;
using POS_Domain.Interfaces.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace POS.ViewModel
{
    public partial class LoginViewModel : ObservableObject, ILoginViewModel
    {

        readonly ILoginService loginService;        
        readonly IViewProductService productservice;
        readonly IAddprouctService Addproductservice;
        readonly ISalesViewSerive salesViewSerive;
        readonly IAddMainDepService MainDepService;
        readonly IviewStockService stockService;  
        readonly IDepartmentService departmentService;
        readonly IPaymentService paymentService;
        readonly IAddQuantityService Quantityservice;


        [ObservableProperty]
        private string _userName;

        [ObservableProperty]
        private string _password;

        public LoginViewModel(ILoginService service , IViewProductService viewProductService, 
            IAddprouctService addprouctService, ISalesViewSerive view, IAddMainDepService main,
            IviewStockService views, IDepartmentService dep, IPaymentService pay ,
            IAddQuantityService qty)
        {
            loginService = service;
            productservice = viewProductService;
            Addproductservice = addprouctService;
            Quantityservice = qty;
            salesViewSerive = view;
            MainDepService = main;
            stockService = views;
            departmentService = dep; 
            paymentService = pay;



        }
       
        [RelayCommand]
        public void Login(object obj)
        {
            var pass = obj as PasswordBox;
            var msg = loginService.CheckValidate(UserName, pass.Password);

            if (msg != "")
            {
                MessageBox.Show(msg);
            }
            else
            {
                MainView mainView = new MainView();
                mainView.DataContext = new MainWindow_ViewModel(productservice , Addproductservice, salesViewSerive, 
                    MainDepService,stockService,departmentService,paymentService, Quantityservice , loginService);
                close.Invoke();
                mainView.ShowDialog();
                
                //ViewProducts product = new ViewProducts();  
                //product.DataContext = new ViewProductsViewModel(productservice, Addproductservice); 
                //product.ShowDialog(); 


            }
        }

        public static Action close;

        [RelayCommand]
        public void Close(object obj)
        {
            close.Invoke();
        }

        //public static Action exitt;
        //[RelayCommand]
        //public void Exitt(object obj)
        //{

        //        if (MessageBox.Show("Do you want to Log out ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //        {
        //        exitt.Invoke(); 
        //        }



        //}

    }

}
