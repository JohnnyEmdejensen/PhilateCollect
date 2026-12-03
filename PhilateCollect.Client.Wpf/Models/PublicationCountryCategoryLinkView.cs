using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Client.Wpf.Models
{
    public class PublicationCountryCategoryLinkView
    {
        public long Id { get; set; }
        public string PublicationCountry { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public long PublicationCountryId { get; set; }
        public long CategoryId { get; set; }
    }
}
