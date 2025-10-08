using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Reporting.WinForms;
using POS_Application.Services;
using POS_DataAccess.Models;
using POS_Domain.Interfaces.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Forms.Integration;

namespace POS.ViewModel
{
    public partial class ViewPaymentReports : ObservableObject  
    {
        readonly IPaymentService Payment;
        [ObservableProperty]
        ObservableCollection<PosModel> _Salesdatas;

        [ObservableProperty]
        WindowsFormsHost _ViewRep;

        [ObservableProperty]
        ReportViewer _Reportviewer;

        [ObservableProperty]
        DataTable _Datatable;

        [ObservableProperty]
        ReportDataSource _Datasource;

        public ViewPaymentReports(IPaymentService service)
        {

            Payment = service;
            Salesdatas = new ObservableCollection<PosModel>();
            ViewRep = new WindowsFormsHost();
            Reportviewer = new ReportViewer();
            Datatable = new DataTable();
            Datasource = new ReportDataSource();

            ViewRep.Child = Reportviewer;


            load();
          



        }

        public async void load()
        {
            IEnumerable<PosModel> productData = await Payment.GetDatas();
            Salesdatas = new ObservableCollection<PosModel>(productData);


            Datatable = new DataTable();
            Datatable.Columns.Add("ItemName");
            Datatable.Columns.Add("UnitPrice");
            Datatable.Columns.Add("Barcode ");
            Datatable.Columns.Add("Soldqty");
            Datatable.Columns.Add("Totalsales"); 
            Datatable.Columns.Add(" PaymentType");

            foreach (var item in Salesdatas)
            {
                Datatable.Rows.Add(item.ItemName, item.Unitprice, item.Barcode,item.SoldQty, item.Totalsales, item.PaymentType);
            }



            string _path = System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(System.IO.Directory.GetCurrentDirectory())));
            Reportviewer.LocalReport.ReportPath = _path + "\\View\\report\\Report3.rdlc";
            Reportviewer.LocalReport.DataSources.Clear();
            Datasource = new ReportDataSource()
            {
                Name = "DataSet1",
                Value = Datatable
            };

            Reportviewer.LocalReport.DataSources.Add(Datasource); 
            Reportviewer.SetDisplayMode(DisplayMode.PrintLayout); 
            Reportviewer.ZoomMode = ZoomMode.Percent;
            Reportviewer.ZoomPercent = 150;   
            Reportviewer.Refresh();  

        }
    }
}
