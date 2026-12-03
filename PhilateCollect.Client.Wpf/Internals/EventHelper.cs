using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Client.Wpf.Internals
{
    public class EventHelper
    {

        public delegate void DefaultHandler(object sender, EventArgs e);
        public event DefaultHandler? ContinentCollectionChanged;
        public event DefaultHandler? CountryCollectionChanged;
        public event DefaultHandler? PublicationCountryCollectionChanged;
        public event DefaultHandler? CategoryCollectionChanged;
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
}
