using CommunityToolkit.Mvvm.ComponentModel;
using LiveCharts;
using LiveCharts.Configurations;
using LiveCharts.Helpers;
using LiveCharts.Wpf;
using POS_Application.Services;
using POS_DataAccess.Models;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.ViewModel
{
    public partial class ProductsOverViewViewModel : ObservableObject
    {
        readonly IViewProductService _viewProductService;

        public ChartValues<PosModel> Results { get; set; }
        public ObservableCollection<string> Labels { get; set; }
        public Func<double, string> MillionFormatter { get; set; }

        public object Mapper { get; set; }
        public ProductsOverViewViewModel(IViewProductService service)
        {
            _viewProductService = service;
            Load();
        }
        public void Load()
        {
            Mapper = Mappers.Xy<PosModel>().X((city, index) => index).Y(city => city.Quantity);
            var records = _viewProductService.LoadData();
            Results = records.AsChartValues();
            Labels = new ObservableCollection<string>(records.Select(x => x.ItemName));
        }
    }
}
