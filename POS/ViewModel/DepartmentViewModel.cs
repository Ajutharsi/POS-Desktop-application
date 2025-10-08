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
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace POS.ViewModel
{
    public partial class DepartmentViewModel : ObservableObject, IDepartmentViewModel
    {
        readonly IDepartmentService departmentService;
        readonly IAddprouctService ProductService;
        readonly IAddMainDepService mainDepService;

        //[ObservableProperty]
        //string MainDepartment;

        [ObservableProperty]
        ObservableCollection<PosModel> _MainDepCollection;


        [ObservableProperty]
        PosModel _Posmodel;
       



        public DepartmentViewModel( IAddprouctService product, IDepartmentService departmentService, IAddMainDepService main)
        {
            ProductService = product;
            loadMainDepartment();
            this.departmentService = departmentService;
            mainDepService = main;


            loadMainDepartment();
            Referesh += OnRefereshMethod;
        }

        public static Action Referesh;
        public void OnRefereshMethod()
        {
            loadMainDepartment();


        }

        public void loadMainDepartment()
        {
           MainDepCollection = new ObservableCollection<PosModel>(ProductService.GetMainDepartment());
            foreach (var item in MainDepCollection)
            {
                if(item.Status == true)
                {
                   item.DataName = "Active";
                }
                else
                {
                   item.DataName = "InActive";     
                }
            }
        }

        


        [RelayCommand]
        public void Hyperlink(object obj)
        {
            PosModel pos = (PosModel)obj;
            ViewSubDepartment subdep = new ViewSubDepartment();
            subdep.DataContext = new ViewSubDepartmentViewModel(pos, departmentService);            
            subdep.ShowDialog();
        }



        [RelayCommand]
        public void ADDnew(object obj)
        {
            PosModel pos = (PosModel)obj;
            AddDepartment add = new AddDepartment();
            add.DataContext = new AddMainDepViewModel(mainDepService, pos);
            add.ShowDialog();
            DepartmentViewModel.Referesh.Invoke();


        }
        [RelayCommand]
        public void DepEdit(object obj)
        {
            PosModel posModel = (PosModel)obj; 
            AddDepartment dep = new AddDepartment();
            dep.DataContext = new AddMainDepViewModel(mainDepService, posModel);
            dep.ShowDialog();
            DepartmentViewModel.Referesh.Invoke();
        }

        [RelayCommand]
        public void Delete(object obj)
        {
            PosModel posModel = (PosModel)obj;


            if (MessageBox.Show("Do you want to Delete ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                mainDepService.DeleteProduct(posModel.MainDepId);
                MessageBox.Show("The Main Department in use. can't Delete");
                DepartmentViewModel.Referesh.Invoke();

            }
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
