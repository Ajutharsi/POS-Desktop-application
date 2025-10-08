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
using System.Windows.Forms;
using System.Windows.Forms.Integration;

namespace POS.ViewModel
{
    public partial class ViewItemReport : ObservableObject
    {
        [ObservableProperty]
        ObservableCollection<PosModel> _Datas;

        [ObservableProperty]
        WindowsFormsHost _ViewRep;

        [ObservableProperty]
        ReportViewer _Reportviewer;

        [ObservableProperty]
        DataTable _Table;

        [ObservableProperty]
        ReportDataSource _DataCollection;

        readonly IViewProductService viewProductService;
        public ViewItemReport(IViewProductService service)
        {
            viewProductService = service;
            ViewRep = new WindowsFormsHost();
            DataCollection = new ReportDataSource();
            Table = new DataTable();
            Reportviewer = new ReportViewer();
            ViewRep.Child = Reportviewer;  
            GetProduct();
            InsertDatatable();
        }

        public async void GetProduct()
        {
            IEnumerable<PosModel> productData = await viewProductService.GetProductData();
            Datas = new ObservableCollection<PosModel>(productData);
        }

        public void InsertDatatable()
        {
              Table= new DataTable();
            Table.Columns.Add("ItemId");
            Table.Columns.Add("ItemName");
            Table.Columns.Add("SubDepartmentId");
            Table.Columns.Add("Unitprice");
            Table.Columns.Add("CreateDate");


            data(Table);


            string _path = System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(System.IO.Directory.GetCurrentDirectory())));
            Reportviewer.LocalReport.ReportPath = _path + "\\View\\report\\Report1.rdlc";   
            Reportviewer.LocalReport.DataSources.Clear(); 
            DataCollection = new ReportDataSource()
            {
                Name = "DataSet1",
                Value = Table
            };

            Reportviewer.LocalReport.DataSources.Add(DataCollection);
            Reportviewer.SetDisplayMode(DisplayMode.PrintLayout);
            Reportviewer.ZoomMode = ZoomMode.Percent;
            Reportviewer.ZoomPercent = 150;
            Reportviewer.Refresh();



        }
        public void data(DataTable table)
        {
            foreach (var item in Datas)
            {
                table.Rows.Add(item.ItemId, item.ItemName, item.SubDepartmentId, item.Unitprice, item.CreateDate);

            }
        }

    }
}
