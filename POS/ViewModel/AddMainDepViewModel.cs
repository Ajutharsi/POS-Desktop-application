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
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace POS.ViewModel
{
    public partial class AddMainDepViewModel : ObservableObject, IAddMainDepViewModel
    {
        readonly IAddMainDepService AddMainDepService;

        [ObservableProperty]
        private string _DepartmentName;

        [ObservableProperty]
        decimal _Margin;

        [ObservableProperty]
        bool _DepartmentStatus;

        [ObservableProperty]
        string _DepStatus;


        [ObservableProperty]
        string _Sup_Name;

        [ObservableProperty]
        bool _isSelected = false;

        [ObservableProperty]
        bool _Substackpanelhide = false;

        [ObservableProperty]
        ObservableCollection<PosModel> _ViewListView;

        [ObservableProperty]
        bool _CustomVat = false;

        [ObservableProperty]
        decimal _SubVatPercentage;

        [ObservableProperty]
        string _ButtonName;

        [ObservableProperty]
        int _MainDepartmentId;

        [ObservableProperty]
        int _SubDepId;



        [ObservableProperty]
        bool _IsEnableNewButton = false;

        [ObservableProperty]
        bool _IsEnableSubDep = false;

        [ObservableProperty]
        bool _IsEnableList = false;

        [ObservableProperty]
        bool _IsEnableSaveButton = false;

        [ObservableProperty]
        Visibility _HideDelete = Visibility.Collapsed;

        [ObservableProperty]
        Visibility _HideNewButton = Visibility.Visible;

        [ObservableProperty]
        bool _ISOKButton = true;




        public AddMainDepViewModel(IAddMainDepService service, PosModel pos = null)
        {
            AddMainDepService = service;
            ViewListView = new ObservableCollection<PosModel>();

            if (pos == null)
            {
                ButtonName = "ADD";
                DepartmentStatus = true;
            }

            else
            {
                ButtonName = "UPDATE";
                DepartmentName = pos.MainDepartment;
                Margin = pos.RequiredMargin;
                DepartmentStatus = pos.Status;
                MainDepartmentId = pos.MainDepId;
                ObservableCollection<PosModel> model = new ObservableCollection<PosModel>(AddMainDepService.GetSubDepartmentDatas(pos.MainDepId));

                foreach (var item in model)  
                {
                    ViewListView.Add(item);
                }
                foreach (var item in ViewListView)
                {
                    if (item.SubStatus == true)
                    {
                        item.SubDepStatus = "Active";
                    }
                    else
                    {
                        item.SubDepStatus = "InActive";
                    }
                }

                Sup_Name = ViewListView.Select(x => x.SupDepartment).LastOrDefault();

                IsEnableList = true;
                HideNewButton = Visibility.Visible;
                HideDelete = Visibility.Collapsed;
                IsEnableNewButton = true;


                // AddMainDepService.UpdateMainDep(MainDepartmentId, DepartmentName, Margin, DepartmentStatus);
                //MessageBox.Show("Successfully Updated..");



            }
        }





        partial void OnMarginChanging(decimal value)
        {
            if (value != 0)
            {
                IsEnableNewButton = true;
            }
        }





        public static Action close;

        [RelayCommand]
        public void Close(object obj)
        {
            close.Invoke();
        }

        [RelayCommand]
        public void Add()
        {
            if (string.IsNullOrEmpty(DepartmentName) || (string.IsNullOrWhiteSpace(DepartmentName)) || (DepartmentName.All(sp => char.IsNumber(sp))))
            {
                MessageBox.Show("Invalid DepartmentName");
                return;
            }
            //else if (Margin.ToString().All(sp => char.IsDigit(sp)) == false || Margin <= 0)
            //{
            //    MessageBox.Show("Invalid Margin");
            //    return;
            //}
            else if (DepartmentStatus != true)
            {
                return;
            }


            if (ButtonName == "ADD")
            {
                if (string.IsNullOrEmpty(Sup_Name))
                {

                    if (MessageBox.Show("This Department has No sub Department . Do you want to continue ? ", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {


                        AddMainDepService.AddMainDep(DepartmentName, Margin, DepartmentStatus);
                        MessageBox.Show("Sub Department create as same main department");



                        AddMainDepService.AddSupDep(DepartmentName, DepartmentName, false, 0);
                        MessageBox.Show("Successfully Add Departments..");
                        close.Invoke();

                    }
                    else
                    {
                        IsEnableNewButton = true;
                    }
                }
                else
                {

                    if (string.IsNullOrEmpty(Sup_Name) || (string.IsNullOrWhiteSpace(Sup_Name)) || (Sup_Name.All(sp => char.IsNumber(sp))))

                    {
                        MessageBox.Show("Enter The  DepartmentName");
                        return;
                    }
                    else if (SubVatPercentage.ToString().All(sp => char.IsDigit(sp)) == false || SubVatPercentage <= 0)
                    {
                        MessageBox.Show("Invalid Vat");
                        return;
                    }
                    AddMainDepService.AddMainDep(DepartmentName, Margin, DepartmentStatus);
                    AddMainDepService.AddSupDep(Sup_Name, DepartmentName, CustomVat, SubVatPercentage);
                    MessageBox.Show("Successfully Add Departments..");
                    close.Invoke();
                }
            }
            else
            {
                AddMainDepService.UpdateMainDep(MainDepartmentId, DepartmentName, Margin, DepartmentStatus);

                if (SubDepId != 0)
                {
                    AddMainDepService.UpdateSubDep(SubDepId, Sup_Name, CustomVat, SubVatPercentage);
                }
                else
                {
                    AddMainDepService.AddSupDep(Sup_Name , DepartmentName ,CustomVat  , SubVatPercentage);
                }


                MessageBox.Show("Successfully Updated..");
                close.Invoke();

            }

            //if (string.IsNullOrEmpty(Sup_Name))
            //{
            //    if (MessageBox.Show("This Department has No sub Department . Do you want to continue ? ", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            //    {
            //        AddMainDepService.AddMainDep(DepartmentName, Margin, DepartmentStatus);

            //    }
            //    else
            //    {
            //        IsEnableNewButton = true;
            //        //if (string.IsNullOrEmpty(Sup_Name) || (string.IsNullOrWhiteSpace(Sup_Name)) || (Sup_Name.All(sp => char.IsNumber(sp))))

            //        //{
            //        //    MessageBox.Show("Invalid DepartmentName");
            //        //    return;
            //        //}
            //        //else if (SubVatPercentage.ToString().All(sp => char.IsDigit(sp)) == false || SubVatPercentage <= 0)
            //        //{
            //        //    MessageBox.Show("Invalid Vat");
            //        //    return;
            //        //}
            //        //else
            //        //{
            //        //    AddMainDepService.AddSupDep(Sup_Name, DepartmentName, CustomVat, SubVatPercentage);
            //        //}




            // }






        }


        [RelayCommand]
        public void New()
        {
            IsEnableSubDep = true;
            IsEnableList = false;
            Sup_Name = string.Empty;
            CustomVat = false;
            SubVatPercentage = 0;
            ISOKButton = false;
        }


        partial void OnSup_NameChanging(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                IsEnableSaveButton = true;
                HideNewButton = Visibility.Collapsed;
                HideDelete = Visibility.Visible;
            }
            else
            {
                IsEnableNewButton = false;
            }
        }


        [RelayCommand]
        public void SubDepEnable()
        {
            if (string.IsNullOrEmpty(Sup_Name) || (string.IsNullOrWhiteSpace(Sup_Name)) || (Sup_Name.All(sp => char.IsNumber(sp))))

            {
                MessageBox.Show("Invalid DepartmentName");
                return;
            }
            //else if (SubVatPercentage.ToString().All(sp => char.IsDigit(sp)) == false || SubVatPercentage <= 0)
            //{
            //    MessageBox.Show("Invalid Vat");
            //    return;
            //}

            if (SubDepId == 0)
            {
                PosModel supDept = new()
                {
                    SupDepartment = Sup_Name,
                    VatPercentage = SubVatPercentage,
                    SubStatus = CustomVat

                };
                ViewListView.Add(supDept);
                foreach (var item in ViewListView)
                {
                    if (item.SubStatus == true)
                    {
                        item.SubDepStatus = "Active";
                    }
                    else
                    {
                        item.SubDepStatus = "InActive";
                    }
                }
                if (ViewListView.Count > 0)
                {
                    ISOKButton = true;
                    HideDelete = Visibility.Collapsed;
                    HideNewButton = Visibility.Visible;
                    IsEnableNewButton = true;
                    IsEnableSubDep = false;
                    IsEnableList = true;  
                }
            }
            else
            {
                PosModel posmodel = ViewListView.Where(x => x.SubDepId == SubDepId).FirstOrDefault();

                if (posmodel != null)
                {
                    ViewListView.Remove(posmodel);

                    PosModel pos = new PosModel()
                    {
                        SupDepartment = Sup_Name,
                        SubStatus = CustomVat,
                        VatPercentage = SubVatPercentage,
                    };
                    ViewListView.Add(pos);
                };
                //posmodel.SupDepartment = Sup_Name;
                //posmodel.SubStatus = CustomVat;
                //posmodel.VatPercentage = ;

                //int index = ViewListView.IndexOf(posmodel);
                //ViewListView[index] = posmodel;

                // AddMainDepService.UpdateSubDep(SubDepId, Sup_Name, CustomVat, SubVatPercentage); 
            }


        }





        [RelayCommand]
        public void Delete()
        {
            Sup_Name = string.Empty;
            CustomVat = false;
            SubVatPercentage = 0;

            HideNewButton = Visibility.Visible;
            HideDelete = Visibility.Collapsed;
            IsEnableSubDep = false;
            IsEnableNewButton = true;
        }


        [RelayCommand]
        public void DeleteList(object obj)
        {
            PosModel pos = (PosModel)obj;
            if (MessageBox.Show(" Do you want to Delete ? ", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var result = ViewListView.Where(x => x.SupDepartment == pos.SupDepartment).ToList();
                foreach (var item in result)
                {
                    ViewListView.Remove(item);
                    Sup_Name = string.Empty;
                    CustomVat = false;
                    SubVatPercentage = 0;
                }
            }
        }

        [RelayCommand]

        public void Edit(object obj)
        {
            PosModel pos = (PosModel)obj;

            SubDepId = pos.SubDepId;

            Sup_Name = pos.SupDepartment;
            CustomVat = pos.SubStatus;
            SubVatPercentage = pos.VatPercentage;

            IsEnableSubDep = true;
        }




        //partial void OnDepartmentStatusChanging(bool value)
        //{
        //    if(value != false)
        //    {
        //        Substackpanelhide= true;
        //        IsSelected = false;
        //       // IsInsert = true
        //    }
        //}
        //public AddMainDepViewModel(IAddMainDepService service, PosModel pos = null)
        //{
        //    AddMainDepService = service;
        //    ViewListView = new ObservableCollection<PosModel>();

        //    if (pos == null)
        //    {
        //        ButtonName = "ADD";
        //    }

        //    else
        //    {
        //        ButtonName = "UPDATE";

        //        DepartmentName = pos.MainDepartment;
        //        Margin = pos.RequiredMargin;
        //        DepartmentStatus = pos.Status;
        //        MainDepartmentId = pos.MainDepId;



        //        loadData(pos.MainDepId);

        //        Sup_Name = ViewListView.Select(x => x.SupDepartment).FirstOrDefault();
        //        CustomVat = ViewListView.Select(x => x.SubStatus).FirstOrDefault();
        //        SubVatPercentage = ViewListView.Select(x => x.VatPercentage).FirstOrDefault();




        //    }
        //}



        //PosModel modelll = new();

        //public void loadData(int id) 
        //{

        //    IEnumerable<PosModel> productData = AddMainDepService.GetSubDepartmentDatas(id);
        //    ViewListView = new ObservableCollection<PosModel>(productData);

        //    foreach (var item in ViewListView)
        //    {
        //        if (item.SubStatus == true)
        //        {
        //            item.SubDepStatus = "Active";
        //        }
        //        else
        //        {
        //            item.SubDepStatus = "InActive";
        //        }
        //    }

        //}




        //[RelayCommand]
        //public void Add()
        //{
        //    if (string.IsNullOrEmpty(DepartmentName) || (string.IsNullOrWhiteSpace(DepartmentName)) || (DepartmentName.All(sp => char.IsNumber(sp))))

        //    {
        //        MessageBox.Show("Invalid DepartmentName");
        //        return;
        //    }
        //    else if (Margin.ToString().All(sp => char.IsDigit(sp)) == false || Margin <= 0)
        //    {
        //        MessageBox.Show("Invalid Margin");
        //        return;
        //    }

        //    if (ButtonName == "ADD")
        //    {

        //        AddMainDepService.AddMainDep(DepartmentName, Margin, DepartmentStatus);
        //        MessageBox.Show("Successfully Add Maindepartment..");
        //    }
        //    else
        //    {
        //        AddMainDepService.UpdateMainDep(MainDepartmentId, DepartmentName, Margin, DepartmentStatus);
        //        MessageBox.Show("Successfully Updated..");
        //    }




        //    //AddMainDepService.AddMainDep(DepartmentName, Margin, DepartmentStatus);



        //    // AddMainDepService.AddSupDep(SubDep );



        //    //close.Invoke();


        //}


        //[RelayCommand]
        //public void SubDepEnable()
        //{

        //    if (string.IsNullOrEmpty(Sup_Name) || (string.IsNullOrWhiteSpace(Sup_Name)) || (Sup_Name.All(sp => char.IsNumber(sp))))

        //    {
        //        MessageBox.Show("Invalid DepartmentName");
        //        return;
        //    }
        //    else if (SubVatPercentage.ToString().All(sp => char.IsDigit(sp)) == false || SubVatPercentage <= 0)
        //    {
        //        MessageBox.Show("Invalid Vat");
        //        return;
        //    }


        //    PosModel supDept = new()
        //    {
        //        SupDepartment = Sup_Name,
        //        VatPercentage = SubVatPercentage,
        //        SubStatus = CustomVat

        //    };

        //    if (SubDepId != 0)
        //    {


        //        PosModel posmodel = ViewListView.Where(x => x.SubDepId == SubDepId).FirstOrDefault();

        //        if (posmodel != null)
        //        {
        //            posmodel.SupDepartment = Sup_Name;
        //            posmodel.SubStatus = CustomVat;
        //            posmodel.VatPercentage = SubVatPercentage;

        //            int index = ViewListView.IndexOf(posmodel);
        //            ViewListView[index] = posmodel;
        //            AddMainDepService.UpdateSubDep(SubDepId, Sup_Name, CustomVat, SubVatPercentage);
        //        }

        //    }
        //    else
        //    {
        //        ViewListView.Add(supDept);
        //        foreach (var item in ViewListView)
        //        {
        //            if (item.SubStatus == true)
        //            {
        //                item.SubDepStatus = "Active";
        //            }
        //            else
        //            {
        //                item.SubDepStatus = "InActive";
        //            }
        //        }
        //        AddMainDepService.AddSupDep(Sup_Name, DepartmentName, CustomVat, SubVatPercentage);
        //        MessageBox.Show("Successfully Add Sub DePartment");
        //    }


        //}

        //[RelayCommand]
        //public void New()
        //{
        //    Substackpanelhide = true;
        //    IsSelected = false;
        //    Sup_Name = string.Empty;
        //    CustomVat = false;
        //    SubVatPercentage = 0;

        //}

        //[RelayCommand]

        //public void Edit(object obj)
        //{
        //    PosModel pos = (PosModel)obj;

        //    SubDepId = pos.SubDepId;

        //    Sup_Name = pos.SupDepartment;
        //    CustomVat = pos.SubStatus;
        //    SubVatPercentage = pos.VatPercentage;





        //    // AddMainDepService.UpdateSubDep(SubDepId,Sup_Name, CustomVat, SubVatPercentage);   
        //    // MessageBox.Show("Successfully Updated..");


        //}



        //[RelayCommand]
        //public void Delete(object obj)
        //{
        //    PosModel posModel = (PosModel)obj;


        //    if (MessageBox.Show("Do you want to Delete ? ", "Close Window", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        //    {

        //        var result = ViewListView.Where(x => x.SupDepartment == posModel.SupDepartment).ToList();
        //        foreach (var item in result)
        //        {
        //            ViewListView.Remove(item);
        //        }
        //        AddMainDepService.DeleteSubDep(posModel.SubDepId);


        //        DepartmentViewModel.Referesh.Invoke();

        //    }
        //}

    }
}




