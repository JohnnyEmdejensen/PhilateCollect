using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PhilateCollect.Client.Wpf.Components
{
    /// <summary>
    /// Interaction logic for StockItem.xaml
    /// </summary>
    public partial class StockItem : UserControl
    {
        private Entity.Stock? _stock;
        public StockItem()
        {
            InitializeComponent();            
        }

        public void Iniitialize()
        {
            _stock = DataContext as Entity.Stock;
            if (_stock == null) return;
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            FillControls();
            Mouse.OverrideCursor = c;
        }

        private void FillControls()
        {
            App.DialogHelper.FillConditionCombobox(cboCondition, App.DataShare.ConditionCollection);
            App.DialogHelper.FillLocationCombobox(cboLocation, App.DataShare.LocationCollection);
            App.DialogHelper.FillSupplierDealCombobox(cboSupplierdeal, App.DataShare.SupplierDealCollection);
        }
        private void btnQuantityUp_Click(object sender, RoutedEventArgs e)
        {
            int q = 0;
            int.TryParse(txtQuantity.Text, out q);
            q++;
            txtQuantity.Text = q.ToString();
        }

        private void btnQuantityDown_Click(object sender, RoutedEventArgs e)
        {
            int q = 0;
            int.TryParse(txtQuantity.Text, out q);
            q--;
            if (q < 0) q = 1;
            txtQuantity.Text = q.ToString();
        }

        private void btnDeleteStock_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
