using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Client.Wpf.Internals
{
    public class EventHelper
    {

        public delegate void DefaultHandler(object sender, EventArgs e);
        public delegate void StampHandler(object sender, StampEventArgs e);
        public event DefaultHandler? ContinentCollectionChanged;
        public event DefaultHandler? CountryCollectionChanged;
        public event DefaultHandler? PublicationCountryCollectionChanged;
        public event DefaultHandler? CategoryCollectionChanged;
        public event DefaultHandler? PublicationCountryCategoryLinkCollectionChanged;
        public event DefaultHandler? PublicationCountryCategoryLinkViewCollectionChanged;
        public event DefaultHandler? ColorCollectionChanged;
        public event DefaultHandler? CatalogCollectionChanged;
        public event DefaultHandler? CoinCollectionChanged;
        public event DefaultHandler? PublicationCountryCoinLinkViewCollectionChanged;
        public event DefaultHandler? PublicationCountryCoinLinkCollectionChanged;
        public event DefaultHandler? StampCollectionChanged;
        public event DefaultHandler? StampViewCollectionChanged;
        public event StampHandler? SelectedStampChanged;
        public event StampHandler? StampInfoChanged;
        public event DefaultHandler? TopicCollectionChanged;
        public event DefaultHandler? ConditionCollectionChanged;
        public event DefaultHandler? LocationCollectionChanged;
        public event DefaultHandler? SupplierCollectionChanged;
        public event DefaultHandler? SupplierViewCollectionChanged;
        public event DefaultHandler? SupplierDealCollectionChanged;
        public event DefaultHandler? SupplierDealViewCollectionChanged;

        public void RaiseSupplierDealViewCollectionChangedEvent()
        {
            SupplierDealViewCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseSupplierDealCollectionChangedEvent()
        {
            SupplierDealCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseSupplierViewCollectionChangedEvent()
        {
            SupplierViewCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseSupplierCollectionChangedEvent()
        {
            SupplierCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseLocationCollectionChangedEvent()
        {
            LocationCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseConditionCollectionChangedEvent()
        {
            ConditionCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseTopicCollectionChangedEvent()
        {
            TopicCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseStampInfoChangedEvent(Entity.Stamp Stamp)
        {
            StampInfoChanged?.Invoke(this, new StampEventArgs(Stamp));
        }
        public void RaiseSelectedStampChangedEvent(Entity.Stamp Stamp)
        {
            SelectedStampChanged?.Invoke(this, new StampEventArgs(Stamp));
        }
        public void RaiseStampViewCollectionChangedEvent()
        {
            StampViewCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseStampCollectionChangedEvent()
        {
            StampCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaisePublicationCountryCoinLinkViewCollectionChangedEvent()
        {
            PublicationCountryCoinLinkViewCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaisePublicationCountryCoinLinkCollectionChangedEvent()
        {
            PublicationCountryCoinLinkCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseCoinCollectionChangedEvent()
        {
            CoinCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseCatalogCollectionChangedEvent()
        {
            CatalogCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseColorCollectionChangedEvent()
        {
            ColorCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaisePublicationCountryCategoryLinkViewCollectionChangedEvent()
        {
            PublicationCountryCategoryLinkViewCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaisePublicationCountryCategoryLinkCollectionChangedEvent()
        {
            PublicationCountryCategoryLinkCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseCategoryCollectionChangedEvent()
        {
            CategoryCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaisePublicationCountryCollectionChangedEvent()
        {
            PublicationCountryCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseCountryCollectionChangedEvent()
        {
            CountryCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
        public void RaiseContinentCollectionChangedEvent()
        {
            ContinentCollectionChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public class StampEventArgs
    {
        public Entity.Stamp Stamp { get; set; }
        public StampEventArgs(Entity.Stamp stamp)
        {
            Stamp = stamp;
        }
    }
}
