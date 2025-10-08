using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Reporting.WinForms;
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
    public partial class ViewMainReport : ObservableObject
    {
        [ObservableProperty]
        ObservableCollection<PosModel> _MainDepCollection;

        [ObservableProperty]
        DataTable _Table;

        [ObservableProperty]
        WindowsFormsHost _ViewRep;

        [ObservableProperty]
        ReportViewer _Reportviewer;

        [ObservableProperty]
        ReportDataSource _DataCollection;



        readonly IAddprouctService _MainDept;
        public ViewMainReport(IAddprouctService service)
        {
            _MainDept = service;
            ViewRep = new WindowsFormsHost();
            Reportviewer = new ReportViewer();
            ViewRep.Child = Reportviewer;
            DataCollection = new ReportDataSource();
            MainDepCollection = new ObservableCollection<PosModel>();
            Table = new DataTable();
            MainDepCollection = new ObservableCollection<PosModel>(_MainDept.GetMainDepartment());

            InsertDatatable();
            


        }

        public void InsertDatatable()
        {
            Table = new DataTable();
            Table.Columns.Add("MainDepId");
            Table.Columns.Add("MainDepartment");
            Table.Columns.Add("RequiredMargin");
            Table.Columns.Add("Status");

            data(Table);


            string _path = System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(System.IO.Path.GetDirectoryName(System.IO.Directory.GetCurrentDirectory())));
            Reportviewer.LocalReport.ReportPath = _path + "\\View\\report\\Report2.rdlc";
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
            foreach (var item in MainDepCollection)
            {
                table.Rows.Add(item.MainDepId, item.MainDepartment, item.RequiredMargin, item.Status);

            
        }
    }


    }
}
