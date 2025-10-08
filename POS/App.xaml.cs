using Microsoft.Extensions.DependencyInjection;
using POS.View;
using POS.ViewModel;
using POS_Application.Services;
using POS_DataAccess.Repositories;
using POS_Domain.Interfaces.Service;
using POS_Domain.Interfaces.ViewModel;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.DirectoryServices;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace POS
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static ServiceProvider serviceProvider;
        static ServiceCollection services;
        public App()
        {

            services = new ServiceCollection();
            ConfigureServices(services);
            services.AddTransient(Provider => new Login
            {
                DataContext = Provider.GetRequiredService<ILoginViewModel>()
            });
            serviceProvider = services.BuildServiceProvider();
        }
        private void ConfigureServices(ServiceCollection services)
        {
            // service
            services.AddTransient<ILoginService, LoginService>();
            services.AddTransient<IViewProductService, ViewProduct>();
            services.AddTransient<IAddprouctService, AddproductService>();
            services.AddTransient<ISalesViewSerive, SalesViewSerive>();
            services.AddTransient<IAddMainDepService, AddMainDepService>();
            services.AddTransient<IviewStockService, ViewStockService>();
            services.AddTransient<IDepartmentService, DepartmentService>();
            services.AddTransient<IPaymentService, PaymentService>();
            services.AddTransient<IAddQuantityService, AddQuantityService>();
            

            //View Model
            services.AddTransient<ILoginViewModel, LoginViewModel>();
            services.AddTransient<IViewProductViewModel, ViewProductsViewModel>();
            services.AddTransient<IAddproductViewModel, addproductViewModel>();
            services.AddTransient<IMainWindow_ViewModel, MainWindow_ViewModel>();
            services.AddTransient<ISalesViewViewModel, SalesViewViewModel>();
            services.AddTransient<IAddMainDepViewModel, AddMainDepViewModel>();
            services.AddTransient<IstockViewModel, ViewStockViewModel>();
            services.AddTransient<IDepartmentViewModel, DepartmentViewModel>();
            services.AddTransient<IPaymentViewModel, PaymentViewModel>();
            services.AddTransient<IAddQuantityViewModel, AddQuantityViewModel>();
            services.AddTransient<IViewSubDepartment, ViewSubDepartmentViewModel>();
            


            //Repository
            services.AddTransient<LoginRepository>();
            services.AddTransient<AddproductRepository>();
            services.AddTransient<SalesRepository>();
            services.AddTransient<AddMainDepRepository>();
            services.AddTransient<ViewStockRepository>();
            services.AddTransient<DepartmentRepository>();
            services.AddTransient<PaymentRepository>();
            services.AddTransient<AddQuantityRepository>();

            services.AddSingleton<Login>();


        }

        public static ServiceProvider getservice()
        {
            return serviceProvider;

        }

        private void OnStartup(object sender, StartupEventArgs e)
        {
            var mainWindow = serviceProvider.GetService<Login>();
            mainWindow.Show();
        }
    }
}
