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
using System.Windows;

namespace POS.ViewModel
{
    public partial class ViewSubDepartmentViewModel : ObservableObject, IViewSubDepartment
    {
        readonly IDepartmentService departmentService;

        [ObservableProperty]
        int _DepId;

        [ObservableProperty]
        string _MainDepName;

        [ObservableProperty]
        ObservableCollection<PosModel> _SubDepCollection;

        [ObservableProperty]
        Visibility _ListViewVisible = Visibility.Collapsed;

        [ObservableProperty]
        Visibility _MessageVisible = Visibility.Collapsed;

        public ViewSubDepartmentViewModel(PosModel pos, IDepartmentService service)
        {
            DepId = pos.MainDepId;
            MainDepName = pos.MainDepartment;
            departmentService = service;
            LoadSubdepartment();
        }

        public void LoadSubdepartment()
        {
            SubDepCollection = new ObservableCollection<PosModel>(departmentService.GetSubDepartment(DepId));
            if (SubDepCollection.Count > 0)
            {
                ListViewVisible = Visibility.Visible;
                MessageVisible = Visibility.Collapsed;
            }
            else
            {
                ListViewVisible = Visibility.Collapsed;
                MessageVisible = Visibility.Visible;
            }
        }

        public static Action Close;

        [RelayCommand]
        public void Ok()
        {
            Close.Invoke();
        }
    }

}
