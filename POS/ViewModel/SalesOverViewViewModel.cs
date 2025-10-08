using CommunityToolkit.Mvvm.ComponentModel;
using LiveCharts.Configurations;
using LiveCharts;
using POS_DataAccess.Models;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using POS_Application.Services;
using POS.View;
using LiveCharts.Wpf;
using System.Runtime.InteropServices;

namespace POS.ViewModel
{
    public partial class SalesOverViewViewModel : ObservableObject
    {
        readonly ISalesViewSerive _SalesViewSerive;


        private string[] _Labels;
        public string[] Labels { get => _Labels; set { _Labels = value; OnPropertyChanged(); } }

        [ObservableProperty]
        LineSeries _SalesTotal;

        public SeriesCollection Collection { get; set; }
        public Func<double, string> YFormatter { get; set; }

        public SalesOverViewViewModel(ISalesViewSerive sales)
        {
            _SalesViewSerive = sales;
            Collection = new SeriesCollection();
            Load();
        }
        public void Load()
        {
            var data = _SalesViewSerive.LoadSalesData();
            Labels = data.Select(x => x.ItemName).Distinct().ToArray();
            ChartValues<int> sales = new ChartValues<int>();
            if (data != null)
            {
                var a = data.Select(x => x).ToList();
                foreach (var item in a)
                {
                    sales.Add(item.SoldQty);
                }

                Collection = new SeriesCollection();
                {
                    SalesTotal = new LineSeries
                    {
                        Title = null,
                        Values = sales,
                    };

                }
                YFormatter = value => value.ToString("C");

                Collection.Add(SalesTotal);
            }
        }
    }
}



