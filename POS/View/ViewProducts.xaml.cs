using POS.ViewModel;
using POS_Application.Services;
using POS_Domain.Interfaces.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace POS.View
{
    /// <summary>
    /// Interaction logic for ViewProducts.xaml
    /// </summary>
    public partial class ViewProducts : UserControl
    {

        public ViewProducts()
        {
            InitializeComponent();

            //ViewProductsViewModel.closee = new Action(this.Close);
            // ViewProductsViewModel.exitt = new Action(this.Exitt);
           // ViewProductsViewModel.close = new Action(Close);
            

        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
} 
