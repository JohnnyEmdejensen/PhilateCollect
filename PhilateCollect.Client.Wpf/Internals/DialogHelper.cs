using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows.Documents;

namespace PhilateCollect.Client.Wpf.Internals
{
    public class DialogHelper
    {
        public void ShowLocations(Entity.Location? Location)
        {
            Dialogs.LocationDialog frm = new Dialogs.LocationDialog
            {
                DataContext = Location,
            };
            frm.Show();
        }
        public void ShowSupplierdeals(Entity.SupplierDeals? Deal)
        {
            Dialogs.SupplierdealDialog frm = new Dialogs.SupplierdealDialog
            {
                DataContext = Deal,
            };
            frm.Show();
        }
        public void ShowSuppliers(Entity.Supplier? Supplier)
        {
            Dialogs.SupplierDialog frm = new Dialogs.SupplierDialog
            {
                DataContext = Supplier
            };
            frm.Show();
        }
        public void ShowTopics(Entity.Topic? Topic)
        {
            Dialogs.TopicDialog frm = new()
            {
                DataContext = Topic,
            };
            frm.Show();
        }
        public void ShowStamp(Entity.Stamp? Stamp)
        {
            Dialogs.StampDialog frm = new()
            {
                DataContext = Stamp
            };
            frm.Show();
        }
        public void ShowPublicationCountryCoinLinks(Entity.PublicationCountryCoinLink? Link)
        {
            Dialogs.PublicatedCountryCoinDialog frm = new()
            {
                DataContext = Link
            };
            frm.Show();
        }
        public void ShowCoins(Entity.Coin? Coin)
        {
            Dialogs.CoinDialog frm = new()
            {
                DataContext = Coin,
            };
            frm.Show();
        }
        public void ShowCatalogs(Entity.Catalog? Catalog)
        {
            Dialogs.CatalogDialog frm = new()
            {
                DataContext = Catalog,
            };
            frm.Show();
        }
        public void ShowColors(Entity.Color? Color)
        {
            Dialogs.ColorDialog frm = new()
            {
                DataContext = Color,
            };
            frm.Show();
        }
        public void ShowPublicationCountryCategoryLink(Entity.PublicationCountryCategoryLink? Link)
        {
            Dialogs.PublicatedCountryCategoryDialog frm = new Dialogs.PublicatedCountryCategoryDialog
            {
                DataContext = Link,
            };
            frm.Show();
        }
        public void ShowCategories(Entity.Category? Category)
        {
            Dialogs.CategoryDialog frm = new Dialogs.CategoryDialog
            {
                DataContext = Category,
            };
            frm.Show();
        }
        public void ShowPublicationCountries(Entity.PublicationCountry? PublicationCountry)
        {
            Dialogs.PublicationCountryDialog frm = new Dialogs.PublicationCountryDialog
            {
                DataContext = PublicationCountry,
            };
            frm.Show();
        }   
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
        public void FillCountryCombobox(ComboBox Ctrl, List<Entity.Country>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Name";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillCatalogCombobox(ComboBox Ctrl, List<Entity.Catalog>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillPublicationCountryCombobox(ComboBox Ctrl, List<Entity.PublicationCountry>? Items)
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
        public void FillPublicationCountryGrid(DataGrid Ctrl, List<Entity.PublicationCountry>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillCategoryGrid(DataGrid Ctrl, List<Entity.Category>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillPublicationCountryComboBox(ComboBox Ctrl, List<Entity.PublicationCountry>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillCategoryComboBox(ComboBox Ctrl, List<Entity.Category>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillPublicationCountryLinkGrid(DataGrid Ctrl, List<Models.PublicationCountryCategoryLinkView>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillColorGrid(DataGrid Ctrl, List<Entity.Color>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillCatalogGrid(DataGrid Ctrl, List<Entity.Catalog>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillCoinGrid(DataGrid Ctrl, List<Entity.Coin>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillPublicationCountryCoinLinkGrid(DataGrid Ctrl, List<Models.PublicationCountryCoinLinkView>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillCoinCombobox(ComboBox Ctrl, List<Entity.Coin>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillColorCombobox(ComboBox Ctrl, List<Entity.Color>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillTopicGrid(DataGrid Ctrl, List<Entity.Topic>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillTopicCombobox(ComboBox Ctrl, List<Entity.Topic>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillConditionCombobox(ComboBox Ctrl, List<Entity.Condition>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillLocationCombobox(ComboBox Ctrl, List<Entity.Location>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillSupplierDealCombobox(ComboBox Ctrl, List<Entity.SupplierDeals>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Value";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillSupplierGrid(DataGrid Ctrl, List<Models.SupplierView>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillSupplierCombobox(ComboBox Ctrl, List<Entity.Supplier>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.DisplayMemberPath = "Name";
            Ctrl.SelectedValuePath = "Id";
            Ctrl.EndInit();
        }
        public void FillSupplierDealGrid(DataGrid Ctrl, List<Models.SupplierdealView>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
        public void FillLocationGrid(DataGrid Ctrl, List<Entity.Location>? Items)
        {
            Ctrl.BeginInit();
            Ctrl.ItemsSource = Items;
            Ctrl.EndInit();
        }
    }
}
