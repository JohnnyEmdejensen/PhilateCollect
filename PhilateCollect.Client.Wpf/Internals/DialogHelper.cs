using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace PhilateCollect.Client.Wpf.Internals
{
    public class DialogHelper
    {
        public void ShowContinents(Entity.Continent? Continent)
        {
            Dialogs.ContinentDialog frm = new Dialogs.ContinentDialog
            {
                DataContext = Continent,
            };
            frm.Show();
        }
        public void ShowCountries(Entity.Country? Country)
        {
            Dialogs.CountryDialog frm = new Dialogs.CountryDialog()
            {
                DataContext = Country
            };
            frm.Show();
        }

        public void FillContinentCombobox(ComboBox Ctrl, List<Entity.Continent>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }

        public void FillCountryGrid(DataGrid Ctrl, List<Entity.Country>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }

        public void FillContinentsGrid(DataGrid Ctrl, List<Entity.Continent>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = App.DataShare.ContinentCollection;
            Ctrl.EndInit();
        }
    }
}
