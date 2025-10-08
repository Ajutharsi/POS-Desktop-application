using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using POS.View;
using POS.View.report;
using POS_Application.Services;
using POS_Domain.Interfaces.Service;
using POS_Domain.Interfaces.ViewModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace POS.ViewModel
{
    public partial class MainWindow_ViewModel : ObservableObject, IMainWindow_ViewModel
    {
        
        readonly IViewProductService service;
        readonly IAddprouctService product;
        readonly ISalesViewSerive sales;
        readonly IAddMainDepService MainDepService;
        readonly IviewStockService views;
        readonly IDepartmentService department;
        readonly IPaymentService payment;
        readonly IAddQuantityService Quantityservice;
        readonly ILoginService Loginservice;

        [ObservableProperty]
        UserControl _Control;

        public MainWindow_ViewModel(IViewProductService viewProductService, 
            IAddprouctService addprouctService, ISalesViewSerive salesView, 
            IAddMainDepService main, IviewStockService viewstock, IDepartmentService deps, 
            IPaymentService pays, IAddQuantityService qtyservice ,
            ILoginService login)
        {
            service = viewProductService;
            product = addprouctService;
            Quantityservice = qtyservice;
            sales = salesView;
            MainDepService = main;
            views = viewstock;
            department = deps;
            payment = pays;           
            Loginservice = login;
            Control = new UserControl();
            ViewProduct();


        }


        // Products
        [RelayCommand]
        public void ViewProduct()
        {

            ViewProductsViewModel model = new ViewProductsViewModel(service, product, MainDepService);
            Control.Content = new ViewProducts();
            Control.DataContext = model;
        }

        // Sales
        [RelayCommand]
        public void ViewSales()
        {
            SalesViewViewModel viewmodel = new SalesViewViewModel(sales);
            Control.Content = new Salesview();
            Control.DataContext = viewmodel;
        }

        // stocks
        [RelayCommand]

        public void ViewStock()
        {
            ViewStockViewModel view = new ViewStockViewModel(views, Quantityservice);
            Control.Content = new ViewStock();
            Control.DataContext = view;

        }

        // View Department
        [RelayCommand]
        public void ViewDepartment()
        {
            DepartmentViewModel dep = new DepartmentViewModel(product, department, MainDepService);
            Control.Content = new Department();
            Control.DataContext = dep;


        }

        //ViewPayment
        [RelayCommand]
        public void ViewPayment()
        {
            PaymentViewModel pay = new PaymentViewModel(payment);
            Control.Content = new Payment();
            Control.DataContext = pay;
        }

        // View report
        [RelayCommand]
        public void ViewReport()
        {
            ViewItemReport report = new ViewItemReport(service);
            Control.Content = new ViewItem();
            Control.DataContext = report;
        }

        [RelayCommand]
        public void ViewMainDeptReport()
        {
            ViewMainReport rep = new ViewMainReport(product);
            Control.Content = new ViewMainDep();
            Control.DataContext = rep;
        }

        [RelayCommand]
        public void SalesReport()
        {
            ViewPaymentReports report = new ViewPaymentReports(payment);
            Control.Content = new ViewPaymentReport();
            Control.DataContext = report;
        }

        // products over view
        [RelayCommand]
        public void ProductsOverView()
        {
            ProductsOverViewViewModel model = new ProductsOverViewViewModel(service);
            Control.Content = new ProductsOverview();
            Control.DataContext = model;    
        }

        // Sales Over view
        [RelayCommand]
        public void SalesOverView()
        {
            SalesOverViewViewModel model = new SalesOverViewViewModel(sales);
            Control.Content = new SalesOverView();
            Control.DataContext = model;
        }




        public static Action Close;

        [RelayCommand]
        public void Logout(object obj)
        {
            if (MessageBox.Show("Do you want to Logout ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                Login log = new Login();
                log.DataContext = new LoginViewModel(Loginservice, service,
                    product, sales, MainDepService, views, department, payment, Quantityservice);
                Close.Invoke();
                log.ShowDialog();
            }

               

        }

    }
}
