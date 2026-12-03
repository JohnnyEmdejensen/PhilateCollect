using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace PhilateCollect.Client.Wpf.Internals
{
    public class DataShare
    {
        public Repository.Repositories Repositories { get; private set; }
        public List<Entity.Continent>? ContinentCollection { get; private set; }
        public List<Entity.Country>? CountryCollection { get; private set; }
        public List<Entity.PublicationCountry>? PublicationCountryCollection { get; private set; }
        public List<Entity.Category>? CategoryCollection { get; private set; }
        public DataShare()
        {
            Repositories = new();
        }

        public void ResumeEvents()
        {
            Repositories.ContinentRepository.ContinentCreated += ContinentRepository_ContinentCreated;
            Repositories.ContinentRepository.ContinentDeleted += ContinentRepository_ContinentDeleted;
            Repositories.ContinentRepository.ContinentUpdated += ContinentRepository_ContinentUpdated;
            Repositories.CountryRepository.CountryCreated += CountryRepository_CountryCreated;
            Repositories.CountryRepository.CountryDeleted += CountryRepository_CountryDeleted;
            Repositories.CountryRepository.CountryUpdated += CountryRepository_CountryUpdated;
            Repositories.PublicationCountryRepository.PublicationCountryCreated += PublicationCountryRepository_PublicationCountryCreated;
            Repositories.PublicationCountryRepository.PublicationCountryDeleted += PublicationCountryRepository_PublicationCountryDeleted;
            Repositories.PublicationCountryRepository.PublicationCountryUpdated += PublicationCountryRepository_PublicationCountryUpdated;
            Repositories.CategoryRepository.CategoryCreated += CategoryRepository_CategoryCreated;
            Repositories.CategoryRepository.CategoryDeleted += CategoryRepository_CategoryDeleted;
            Repositories.CategoryRepository.CategoryUpdated += CategoryRepository_CategoryUpdated;
        }

        public void GetAllData()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            GetContinents();
            GetCountries();
            GetPublicationCountries();
            GetCategories();
            Mouse.OverrideCursor = c;
        }

        public void GetContinents()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.ContinentRepository.GetAll();
            if (records != null)
                records = records.OrderBy(x => x.Value).ToList();
            ContinentCollection = records;
            App.EventHelper.RaiseContinentCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        public void GetCountries()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.CountryRepository.GetAll();
            if (records != null)
                records = records.OrderBy(x => x.Name).ToList();
            CountryCollection = records;
            App.EventHelper.RaiseCountryCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        private void GetPublicationCountries()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.PublicationCountryRepository.GetAll();
            if (records != null)
                records = records.OrderBy(x => x.Key).ToList();
            PublicationCountryCollection = records;
            App.EventHelper.RaisePublicationCountryCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        private void GetCategories()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.CategoryRepository.GetAll();
            if (records != null)
                records = records.OrderBy(x => x.Value).ToList();
            CategoryCollection = records;
            App.EventHelper.RaiseCategoryCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        private void ContinentRepository_ContinentUpdated(object sender, Repository.ContinentEventArgs e)
        {
            GetContinents();
        }

        private void ContinentRepository_ContinentDeleted(object sender, Repository.ContinentEventArgs e)
        {
            GetContinents();
        }

        private void ContinentRepository_ContinentCreated(object sender, Repository.ContinentEventArgs e)
        {
            GetContinents();
        }
        private void CountryRepository_CountryUpdated(object sender, Repository.CountryEventArgs e)
        {
            GetCountries();
        }

        private void CountryRepository_CountryDeleted(object sender, Repository.CountryEventArgs e)
        {
            GetCountries();
        }

        private void CountryRepository_CountryCreated(object sender, Repository.CountryEventArgs e)
        {
            GetCountries();
        }
        private void PublicationCountryRepository_PublicationCountryUpdated(object sender, Repository.PublicationCountryEventArgs e)
        {
            GetPublicationCountries();
        }

        private void PublicationCountryRepository_PublicationCountryDeleted(object sender, Repository.PublicationCountryEventArgs e)
        {
            GetPublicationCountries();
        }

        private void PublicationCountryRepository_PublicationCountryCreated(object sender, Repository.PublicationCountryEventArgs e)
        {
            GetPublicationCountries();
        }
        private void CategoryRepository_CategoryUpdated(object sender, Repository.CategoryEventArgs e)
        {
            GetCategories();
        }

        private void CategoryRepository_CategoryDeleted(object sender, Repository.CategoryEventArgs e)
        {
            GetCategories();
        }

        private void CategoryRepository_CategoryCreated(object sender, Repository.CategoryEventArgs e)
        {
            GetCategories();
        }
    }
}
