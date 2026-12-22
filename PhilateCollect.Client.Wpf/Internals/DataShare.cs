using PhilateCollect.Repository;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace PhilateCollect.Client.Wpf.Internals
{
    public class DataShare
    {
        private List<Entity.Stamp>? stampCollection;

        public Repository.Repositories Repositories { get; private set; }
        public List<Entity.Continent>? ContinentCollection { get; private set; }
        public List<Entity.Country>? CountryCollection { get; private set; }
        public List<Entity.PublicationCountry>? PublicationCountryCollection { get; private set; }
        public List<Entity.Category>? CategoryCollection { get; private set; }
        public List<Entity.PublicationCountryCategoryLink>? PublicationCountryCategoryLinkCollection { get; private set; }
        public List<Models.PublicationCountryCategoryLinkView>? PublicationCountryCategoryLinkViewCollection { get; private set; }       
        public List<Entity.Color>? ColorCollection { get; private set; }
        public List<Entity.Catalog>? CatalogCollection { get; private set; }
        public List<Entity.Coin>? CoinCollection { get; private set; }
        public List<Entity.PublicationCountryCoinLink>? PublicationCountryCoinLinkCollection { get; private set; }
        public List<Models.PublicationCountryCoinLinkView>? PublicationCountryCoinLinkViewCollection { get; private set; }
        public List<Entity.Topic>? TopicCollection { get; private set; }
        public List<Entity.Condition>? ConditionCollection { get; private set; }
        public List<Entity.Location>? LocationCollection { get; private set; }
        public List<Entity.Supplier>? SupplierCollection { get; private set; }
        public List<Models.SupplierView>? SupplierViewCollection { get; private set; }
        public List<Entity.SupplierDeals>? SupplierDealCollection { get; private set; }
        public List<Models.SupplierdealView>? SupplierDealViewCollection { get; private set; }
        public List<Entity.Stamp>? StampCollection 
        { 
            get => stampCollection;
            set
            {
                stampCollection = value;
                App.EventHelper.RaiseStampCollectionChangedEvent();
            }
        }
        public List<Models.StampView>? StampViewCollection { get; private set; }
        public DataShare()
        {
            Repositories = new();
        }

        public void ResumeEvents()
        {
            App.EventHelper.PublicationCountryCategoryLinkCollectionChanged += EventHelper_PublicationCountryCategoryLinkCollectionChanged;
            App.EventHelper.PublicationCountryCoinLinkCollectionChanged += EventHelper_PublicationCountryCoinLinkCollectionChanged;
            App.EventHelper.StampCollectionChanged += EventHelper_StampCollectionChanged;
            App.EventHelper.SupplierCollectionChanged += EventHelper_SupplierCollectionChanged;
            App.EventHelper.SupplierDealCollectionChanged += EventHelper_SupplierDealCollectionChanged;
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
            Repositories.PublicationCountryCategoryLinkRepository.PublicationCountryCategoryLinkCreated += PublicationCountryCategoryLinkRepository_PublicationCountryCategoryLinkCreated;
            Repositories.PublicationCountryCategoryLinkRepository.PublicationCountryCategoryLinkDeleted += PublicationCountryCategoryLinkRepository_PublicationCountryCategoryLinkDeleted;
            Repositories.PublicationCountryCategoryLinkRepository.PublicationCountryCategoryLinkUpdated += PublicationCountryCategoryLinkRepository_PublicationCountryCategoryLinkUpdated;
            Repositories.ColorRepository.ColorCreated += ColorRepository_ColorCreated;
            Repositories.ColorRepository.ColorDeleted += ColorRepository_ColorDeleted;
            Repositories.ColorRepository.ColorUpdated += ColorRepository_ColorUpdated;
            Repositories.CatalogRepository.CatalogCreated += CatalogRepository_CatalogCreated;
            Repositories.CatalogRepository.CatalogDeleted += CatalogRepository_CatalogDeleted;
            Repositories.CatalogRepository.CatalogUpdated += CatalogRepository_CatalogUpdated;
            Repositories.CoinRepository.CoinCreated += CoinRepository_CoinCreated;
            Repositories.CoinRepository.CoinDeleted += CoinRepository_CoinDeleted;
            Repositories.CoinRepository.CoinUpdated += CoinRepository_CoinUpdated;
            Repositories.PublicationCountryCoinLinkRepository.PublicationCountryCoinLinkCreated += PublicationCountryCoinLinkRepository_PublicationCountryCoinLinkCreated;
            Repositories.PublicationCountryCoinLinkRepository.PublicationCountryCoinLinkDeleted += PublicationCountryCoinLinkRepository_PublicationCountryCoinLinkDeleted;
            Repositories.PublicationCountryCoinLinkRepository.PublicationCountryCoinLinkUpdated += PublicationCountryCoinLinkRepository_PublicationCountryCoinLinkUpdated;
            Repositories.TopicRepository.TopicCreated += TopicRepository_TopicCreated;
            Repositories.TopicRepository.TopicDeleted += TopicRepository_TopicDeleted;
            Repositories.TopicRepository.TopicUpdated += TopicRepository_TopicUpdated;
            Repositories.ConditionRepository.ConditionCreated += ConditionRepository_ConditionCreated;
            Repositories.ConditionRepository.ConditionDeleted += ConditionRepository_ConditionDeleted;
            Repositories.ConditionRepository.ConditionUpdated += ConditionRepository_ConditionUpdated;
            Repositories.LocationRepository.LocationCreated += LocationRepository_LocationCreated;
            Repositories.LocationRepository.LocationDeleted += LocationRepository_LocationDeleted;
            Repositories.LocationRepository.LocationUpdated += LocationRepository_LocationUpdated;
            Repositories.SupplierDealRepository.SupplierDealCreated += SupplierDealRepository_SupplierDealCreated;
            Repositories.SupplierDealRepository.SupplierDealDeleted += SupplierDealRepository_SupplierDealDeleted;
            Repositories.SupplierDealRepository.SupplierDealUpdated += SupplierDealRepository_SupplierDealUpdated;
            Repositories.SupplierRepository.SupplierCreated += SupplierRepository_SupplierCreated;
            Repositories.SupplierRepository.SupplierDeleted += SupplierRepository_SupplierDeleted;
            Repositories.SupplierRepository.SupplierUpdated += SupplierRepository_SupplierUpdated;
        }

        public void GetAllData()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            GetContinents();
            GetCountries();
            GetPublicationCountries();
            GetCategories();
            GetPublicationCountryCategoryLinks();
            GetColors();
            GetCatalogs();
            GetCoins();
            GetPublicationCountryCoinLinks();
            GetTopics();
            GetConditions();
            GetLocations();
            GetSuppliers();
            GetSupplierDeals();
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
                records = records.OrderBy(x => x.Value).ToList();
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
        public void GetPublicationCountryCategoryLinks()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            PublicationCountryCategoryLinkCollection = Repositories.PublicationCountryCategoryLinkRepository.GetAll();
            App.EventHelper.RaisePublicationCountryCategoryLinkCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        public void GetColors()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.ColorRepository.GetAll();
            if (records != null)
                records = records.OrderBy(x => x.Value).ToList();
            ColorCollection = records;
            App.EventHelper.RaiseColorCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        public void GetCatalogs()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = App.DataShare.Repositories.CatalogRepository.GetAll();
            if (records != null)
                records = records.OrderBy(x => x.Value).ToList();
            CatalogCollection = records;
            App.EventHelper.RaiseCatalogCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        public void GetCoins()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = App.DataShare.Repositories.CoinRepository.GetAll();
            if (records != null)
                records = records.OrderBy(x => x.Value).ToList();
            CoinCollection = records;
            App.EventHelper.RaiseCoinCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        public void GetPublicationCountryCoinLinks()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            PublicationCountryCoinLinkCollection = Repositories.PublicationCountryCoinLinkRepository.GetAll();
            App.EventHelper.RaisePublicationCountryCoinLinkCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        private void GetTopics()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.TopicRepository.GetAll();
            if (records != null && records.Count > 0)
                records = records.OrderBy(x => x.Value).ToList();
            TopicCollection = records;
            App.EventHelper.RaiseTopicCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        private void GetConditions()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.ConditionRepository.GetAll();
            if (records != null && records.Count > 0)
                records = records.OrderBy(x => x.Value).ToList();
            ConditionCollection = records;
            App.EventHelper.RaiseConditionCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        private void GetLocations()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.LocationRepository.GetAll();
            if (records != null && records.Count > 0)
                records = records.OrderBy(x => x.Value).ToList();
            LocationCollection = records;
            App.EventHelper.RaiseLocationCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        private void GetSuppliers()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.SupplierRepository.GetAll();
            if (records != null && records.Count > 0)
                records = records.OrderByDescending(x => x.Name).ToList();
            SupplierCollection = records;
            App.EventHelper.RaiseSupplierCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        private void GetSupplierDeals()
        {
            var c = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
            var records = Repositories.SupplierDealRepository.GetAll();
            if (records != null && records.Count > 0)
                records = records.OrderByDescending(x => x.Purchased).ToList();
            SupplierDealCollection = records;
            App.EventHelper.RaiseSupplierDealCollectionChangedEvent();
            Mouse.OverrideCursor = c;
        }
        private void ModelPublicationCountryCategoryLinkCollection()
        {
            if (PublicationCountryCategoryLinkCollection == null) return;
            PublicationCountryCategoryLinkViewCollection = new List<Models.PublicationCountryCategoryLinkView>();
            foreach (var link in PublicationCountryCategoryLinkCollection)
            {
                var country = PublicationCountryCollection?.FirstOrDefault(x => x.Id == link.PublicationCountryId);
                var category = CategoryCollection?.FirstOrDefault(x => x.Id == link.CategoryId);
                var view = new Models.PublicationCountryCategoryLinkView()
                {
                    Id = link.Id,
                    PublicationCountryId = link.PublicationCountryId,
                    CategoryId = link.CategoryId,
                    PublicationCountry = country?.Value ?? string.Empty,
                    Category = category?.Value ?? string.Empty
                };
                PublicationCountryCategoryLinkViewCollection.Add(view);
            }
            if (PublicationCountryCategoryLinkViewCollection != null)
                PublicationCountryCategoryLinkViewCollection = PublicationCountryCategoryLinkViewCollection.OrderBy(x => x.PublicationCountry).ThenBy(x => x.Category).ToList();

            App.EventHelper.RaisePublicationCountryCategoryLinkViewCollectionChangedEvent();
        }
        private void ModelPublicationCountryCoinLinkCollection()
        {
            if (PublicationCountryCoinLinkCollection == null) return;
            PublicationCountryCoinLinkViewCollection = new List<Models.PublicationCountryCoinLinkView>();
            foreach (var link in PublicationCountryCoinLinkCollection)
            {
                var country = PublicationCountryCollection?.FirstOrDefault(x => x.Id == link.PublicationCountryId);
                var coin = CoinCollection?.FirstOrDefault(x => x.Id == link.CoinId);
                var view = new Models.PublicationCountryCoinLinkView()
                {
                    Id = link.Id,
                    PublicationCountryId = link.PublicationCountryId,
                    CoinId = link.CoinId,
                    PublicationCountry = country?.Value ?? string.Empty,
                    Coin = coin?.Value ?? string.Empty
                };
                PublicationCountryCoinLinkViewCollection.Add(view);
            }
            if (PublicationCountryCoinLinkViewCollection != null)
                PublicationCountryCoinLinkViewCollection = PublicationCountryCoinLinkViewCollection.OrderBy(x => x.PublicationCountry).ThenBy(x => x.Coin).ToList();

            App.EventHelper.RaisePublicationCountryCoinLinkViewCollectionChangedEvent();
        }
        private void ModelStampCollection()
        {
            if (stampCollection == null || stampCollection.Count == 0) return;
            StampViewCollection = new();
            foreach (var stamp in stampCollection)
            {
                Models.StampView view = new()
                {
                    CatalogId = stamp.CatalogId,
                    CategoryId = stamp.CategoryId,
                    ClassId = stamp.ClassId,
                    CoinId = stamp.CoinId,
                    ColorId = stamp.ColorId,
                    Description = stamp.Description,
                    Design = stamp.Design,
                    FaceValue = stamp.FaceValue,
                    FormattetIssued = App.ToolsHelper.ConvertIssuedToString(stamp.Issued),
                    Height = stamp.Height,
                    Id = stamp.Id,
                    ImperforationHId = stamp.ImperforationHId,
                    ImperforationVId = stamp.ImperforationVId,
                    Issued = stamp.Issued,
                    Motive = stamp.Motive,
                    Number = stamp.Number,
                    NumberPrefix = stamp.NumberPrefix,
                    NumberSuffix = stamp.NumberSuffix,
                    PublicationCountryId = stamp.PublicationCountryId,
                    TopicId = stamp.TopicId,
                    TypeId = stamp.TypeId,
                    Width = stamp.Width,
                    FormattetNumber = App.ToolsHelper.FormatStampNumber(stamp.Number, stamp.NumberSuffix),
                };
                if (PublicationCountryCollection != null)
                {
                    var item = PublicationCountryCollection.FirstOrDefault(x => x.Id == stamp.PublicationCountryId);
                    if (item != null)
                        view.PublicationCountry = item.Value;
                }
                if (CatalogCollection != null)
                {
                    var item = CatalogCollection.FirstOrDefault(x => x.Id == stamp.CatalogId);
                    if (item != null)
                        view.Catalog = item.Value;
                }
                if (CategoryCollection != null)
                {
                    var item = CategoryCollection.FirstOrDefault(x => x.Id == stamp.CategoryId);
                    if (item != null)
                        view.Category = item.Value;
                }
                if (ColorCollection != null)
                {
                    var item = ColorCollection.FirstOrDefault(x => x.Id == stamp.ColorId);
                    if (item != null)
                        view.Color = item.Value;
                }
                if (TopicCollection != null)
                {
                    var item = TopicCollection.FirstOrDefault(x => x.Id == stamp.TopicId);
                    if (item != null)
                        view.Topic = item.Value;
                }
                StampViewCollection.Add(view);
                App.EventHelper.RaiseStampViewCollectionChangedEvent();
            }
        }
        private void ModelSupplierColection()
        {
            if (SupplierCollection == null || SupplierCollection.Count == 0) return;
            SupplierViewCollection = new();
            foreach (var supplier in SupplierCollection)
            {
                Models.SupplierView s = new Models.SupplierView
                {
                    Address = supplier.Address,
                    City = supplier.City,
                    CountryId = supplier.CountryId,
                    Id = supplier.Id,
                    Name = supplier.Name,
                    Zipcode = supplier.Zipcode,
                };
                if (CountryCollection != null)
                {
                    var country = CountryCollection.FirstOrDefault(x => x.Id == supplier.CountryId);
                    if (country != null)
                    {
                        s.Country = country.Name;
                    }
                }
                SupplierViewCollection.Add(s);
            }
            App.EventHelper.RaiseSupplierViewCollectionChangedEvent();
        }
        private void ModelSupplierDealCollection()
        {
            if (SupplierDealCollection == null || SupplierDealCollection.Count == 0) return;
            SupplierDealViewCollection = new();
            foreach (var deal in SupplierDealCollection)
            {
                Models.SupplierdealView d = new Models.SupplierdealView
                {
                    Description = deal.Description,
                    Id = deal.Id,
                    InvoiceNumber = deal.InvoiceNumber,
                    Items = deal.Items,
                    OrderNumber = deal.OrderNumber,
                    Price = deal.Price,
                    ProductNumber = deal.ProductNumber,
                    Purchased = deal.Purchased,
                    PurchesedFormatted = App.ToolsHelper.ConvertIssuedToString(deal.Purchased),                    
                    SupplierId = deal.SupplierId,
                };
                if (App.DataShare.SupplierCollection != null && App.DataShare.SupplierCollection.Count > 0)
                {
                    var supplier = App.DataShare.SupplierCollection.FirstOrDefault(x => x.Id == deal.SupplierId);
                    if (supplier != null)
                    {
                        d.Supplier = supplier.Name;
                    }
                }
                SupplierDealViewCollection.Add(d);
            }
            App.EventHelper.RaiseSupplierDealViewCollectionChangedEvent();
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
        private void EventHelper_PublicationCountryCategoryLinkCollectionChanged(object sender, EventArgs e)
        {
            ModelPublicationCountryCategoryLinkCollection();
        }
        private void EventHelper_PublicationCountryCoinLinkCollectionChanged(object sender, EventArgs e)
        {
            ModelPublicationCountryCoinLinkCollection();
        }
        private void PublicationCountryCategoryLinkRepository_PublicationCountryCategoryLinkUpdated(object sender, PublicationCountryCategoryLinkEventArgs e)
        {
            GetPublicationCountryCategoryLinks();
        }

        private void PublicationCountryCategoryLinkRepository_PublicationCountryCategoryLinkDeleted(object sender, PublicationCountryCategoryLinkEventArgs e)
        {
            GetPublicationCountryCategoryLinks();
        }

        private void PublicationCountryCategoryLinkRepository_PublicationCountryCategoryLinkCreated(object sender, PublicationCountryCategoryLinkEventArgs e)
        {
            GetPublicationCountryCategoryLinks();
        }
        private void ColorRepository_ColorUpdated(object sender, ColorEventArgs e)
        {
            GetColors();
        }

        private void ColorRepository_ColorDeleted(object sender, ColorEventArgs e)
        {
            GetColors();
        }

        private void ColorRepository_ColorCreated(object sender, ColorEventArgs e)
        {
            GetColors();
        }

        private void CatalogRepository_CatalogUpdated(object sender, CatalogEventArgs e)
        {
            GetCatalogs();
        }

        private void CatalogRepository_CatalogDeleted(object sender, CatalogEventArgs e)
        {
            GetCatalogs();
        }

        private void CatalogRepository_CatalogCreated(object sender, CatalogEventArgs e)
        {
            GetCatalogs();
        }
        private void CoinRepository_CoinUpdated(object sender, CoinEventArgs e)
        {
            GetCoins();
        }

        private void CoinRepository_CoinDeleted(object sender, CoinEventArgs e)
        {
            GetCoins();
        }

        private void CoinRepository_CoinCreated(object sender, CoinEventArgs e)
        {
            GetCoins();
        }

        private void PublicationCountryCoinLinkRepository_PublicationCountryCoinLinkUpdated(object sender, PublicationCountryCoinLinkEventArgs e)
        {
            GetPublicationCountryCoinLinks();
        }

        private void PublicationCountryCoinLinkRepository_PublicationCountryCoinLinkDeleted(object sender, PublicationCountryCoinLinkEventArgs e)
        {
            GetPublicationCountryCoinLinks();
        }

        private void PublicationCountryCoinLinkRepository_PublicationCountryCoinLinkCreated(object sender, PublicationCountryCoinLinkEventArgs e)
        {
            GetPublicationCountryCoinLinks();
        }
        private void EventHelper_StampCollectionChanged(object sender, EventArgs e)
        {
            ModelStampCollection();
        }
        private void EventHelper_SupplierCollectionChanged(object sender, EventArgs e)
        {
            ModelSupplierColection();
        }
        private void EventHelper_SupplierDealCollectionChanged(object sender, EventArgs e)
        {
            ModelSupplierDealCollection();
        }


        private void TopicRepository_TopicUpdated(object sender, TopicEventArgs e)
        {
            GetTopics();
        }

        private void TopicRepository_TopicDeleted(object sender, TopicEventArgs e)
        {
            GetTopics();
        }

        private void TopicRepository_TopicCreated(object sender, TopicEventArgs e)
        {
            GetTopics();
        }
        private void ConditionRepository_ConditionUpdated(object sender, ConditionEventArgs e)
        {
            GetConditions();
        }

        private void ConditionRepository_ConditionDeleted(object sender, ConditionEventArgs e)
        {
            GetConditions();
        }

        private void ConditionRepository_ConditionCreated(object sender, ConditionEventArgs e)
        {
            GetConditions();
        }
        private void LocationRepository_LocationUpdated(object sender, LocationEventArgs e)
        {
            GetLocations();
        }

        private void LocationRepository_LocationDeleted(object sender, LocationEventArgs e)
        {
            GetLocations();
        }

        private void LocationRepository_LocationCreated(object sender, LocationEventArgs e)
        {
            GetLocations();
        }
        private void SupplierRepository_SupplierUpdated(object sender, SupplierEventArgs e)
        {
            GetSuppliers();
        }

        private void SupplierRepository_SupplierDeleted(object sender, SupplierEventArgs e)
        {
            GetSuppliers();
        }

        private void SupplierRepository_SupplierCreated(object sender, SupplierEventArgs e)
        {
            GetSuppliers();
        }
        private void SupplierDealRepository_SupplierDealUpdated(object sender, SupplierDealEventArgs e)
        {
            GetSupplierDeals();
        }

        private void SupplierDealRepository_SupplierDealDeleted(object sender, SupplierDealEventArgs e)
        {
            GetSupplierDeals();
        }

        private void SupplierDealRepository_SupplierDealCreated(object sender, SupplierDealEventArgs e)
        {
            GetSupplierDeals();
        }
    }
}
