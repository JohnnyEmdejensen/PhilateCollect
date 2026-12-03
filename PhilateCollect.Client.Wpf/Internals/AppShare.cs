using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Client.Wpf.Internals
{
    public class AppShare
    {
        public Entity.Continent?  SelectedContinent { get; set; }
        public Entity.Country? SelectedCountry { get; set; }
        public Entity.PublicationCountry? SelectedPublicationCountry { get; set; }
        public Entity.Category? SelectedCategory { get; set; }
    }
}
