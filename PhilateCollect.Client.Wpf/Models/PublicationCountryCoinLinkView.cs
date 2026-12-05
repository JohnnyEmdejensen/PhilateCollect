using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Client.Wpf.Models
{
    public class PublicationCountryCoinLinkView
    {
        public long Id { get; set; }
        public string PublicationCountry { get; set; } = string.Empty;
        public string Coin { get; set; } = string.Empty;
        public long PublicationCountryId { get; set; }
        public long CoinId { get; set; }
    }
}
