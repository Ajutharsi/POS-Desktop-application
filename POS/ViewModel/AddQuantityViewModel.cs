using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using POS_DataAccess.Models;
using POS_Domain.Interfaces.Service;
using POS_Domain.Interfaces.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace POS.ViewModel
{
    public partial class AddQuantityViewModel : ObservableObject, IAddQuantityViewModel
    {
        readonly IAddQuantityService quantityService;
        [ObservableProperty]
        string _ItemName;
        [ObservableProperty]
        int _Quantity;
        [ObservableProperty]
        int _ItemId;

        public AddQuantityViewModel(PosModel model , IAddQuantityService service)
        {
            quantityService = service;
            ItemName = model.ItemName;
            ItemId = model.ItemId;
        }

        [RelayCommand]
        public void QuantityAdd()
        {
            if (Quantity.ToString().All(sp => char.IsDigit(sp)) == false || Quantity <= 0)
            {
                MessageBox.Show("Invalid Quantity");
                return;
            }
            else
            {
                quantityService.UpdateQuantity(Quantity, ItemId);
                MessageBox.Show("Successfully Add Quantity");
                close.Invoke();
            }
           
        }

        public static Action close;

        [RelayCommand]
        public void Close(object obj)
        {
            close.Invoke();
        }
    }
}
