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
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml.Linq;

namespace POS.ViewModel
{
    public partial class addproductViewModel : ObservableObject, IAddproductViewModel
    {
        readonly IAddprouctService service;
        readonly IViewProductViewModel viewProduct;
        readonly IAddMainDepService MainDepartmentService;


        [ObservableProperty]
        private string _ItemName;

        [ObservableProperty]
        private int _Barcode;

        [ObservableProperty]
        private string _BarcodeDescription;

        [ObservableProperty]
        private int _Quantity;

        [ObservableProperty]
        decimal _UnitPrice;

        [ObservableProperty]
        int _ItemId;

        [ObservableProperty]
        ObservableCollection<PosModel> _MainDepartment;

        [ObservableProperty]
        PosModel _SelectMainDep;

        [ObservableProperty]
        tblSupDepartment _SelectSubDep;

        [ObservableProperty]
        ObservableCollection<tblSupDepartment> _subDepartment;

        [ObservableProperty]
        string _ButtonName;

        public addproductViewModel(IAddprouctService addprouctService, IAddMainDepService maindept, PosModel model = null)
        {
            service = addprouctService;
            MainDepartmentService = maindept;
            MainDepartment = new ObservableCollection<PosModel>();
            SubDepartment = new ObservableCollection<tblSupDepartment>();
            SelectMainDep = new PosModel();
            SelectSubDep = new tblSupDepartment();
            if (model == null)
            {
                ButtonName = "ADD";




            }

            else
            {
                ButtonName = "UPDATE";
                ItemId = model.ItemId;
                ItemName = model.ItemName;
                Barcode = model.Barcode;
                BarcodeDescription = model.ItemName;
                Quantity = model.Quantity;
                UnitPrice = model.Unitprice;
                string mainDepartmentString = model.MainDepartment;
                PosModel pos = new PosModel
                {
                    MainDepartment = mainDepartmentString,
                };

                SelectMainDep = pos;


                string sub = model.SupDepartment;
                tblSupDepartment dep = new tblSupDepartment
                {
                    SupDepartment = sub
                };
                SelectSubDep = dep;
            }

            var main = service.GetMainDepartment();

            foreach (var item in main)
            {
                MainDepartment.Add(new PosModel
                {

                    MainDepartment = item.MainDepartment
                });
            }
            var sub1 = service.GetSubDepartment();
            foreach (var item in sub1)
            {
                SubDepartment.Add(new tblSupDepartment
                {
                    SupDepartment = item.SupDepartment
                });
            }

        }


        [RelayCommand]
        public void AddOrUpdate()
        {
            if (string.IsNullOrEmpty(ItemName) || (string.IsNullOrWhiteSpace(ItemName)) || (ItemName.All(sp => char.IsNumber(sp))))

            {
                MessageBox.Show("Invalid ItemName");
                return;
            }
            //else if (UnitPrice.ToString().All(sp => char.IsDigit(sp)) == false || (UnitPrice <= 0))
            //{
            //    MessageBox.Show("Invalid price");
            //    return;
            //}
            else if (Barcode <= 0)
            {
                MessageBox.Show("Invalid Barcode Number");
                return;
            }
            
            
            else if (Quantity.ToString().All(sp => char.IsDigit(sp)) == false || Quantity <= 0)
            {
                MessageBox.Show("Invalid Quantity");
                return;
            }
            else if (SelectMainDep.MainDepartment == null)
            {
                MessageBox.Show("Select Main Department");
                return;
            }
            else if (SelectSubDep.SupDepartment == null)
            {
                MessageBox.Show("Select Sub Department");
                return;
            }





            if (ButtonName == "ADD")
            {
                
                var result = service.CheckProductAlreadyAdd(ItemName);

                if (result.Count() > 0)
                {
                    MessageBox.Show("Already Added this Item...");
                    return;
                }

                var bar = service.CheckBarcodeAlreadyAdd(Barcode);

                if (bar.Count() > 0)
                {
                    MessageBox.Show("Already Added this Barcode...");
                    return;
                   
                }

                else 
                {
                    service.AddItem(ItemName, Quantity, Barcode, UnitPrice, SelectMainDep.MainDepartment, SelectSubDep.SupDepartment);
                    MessageBox.Show("Successfully Added");
                    close.Invoke();
                }
            }
            else
            {
                service.UpdateProduct(ItemId, ItemName, Quantity, Barcode, UnitPrice, SelectMainDep.MainDepartment, SelectSubDep.SupDepartment);
                MessageBox.Show("Successfully Update");
                close.Invoke();
            }

            ViewProductsViewModel.Referesh.Invoke();

        }

        public static Action close;

        [RelayCommand]
        public void Close(object obj)
        {
            close.Invoke();
        }

        partial void OnItemNameChanged(string value)
        {
            if (value.All(sp => char.IsDigit(sp)))
            {
                MessageBox.Show("Can't Start Number in Item Name");
                return;
            }
        }
        [RelayCommand]
        public void AddMain(object obj)
        {
            string name = (string)obj;
           // AddMainDep main = new AddMainDep();
            //main.DataContext = new AddMainDepViewModel(MainDepartmentService, name);
            //main.ShowDialog();

        }

    }
}
