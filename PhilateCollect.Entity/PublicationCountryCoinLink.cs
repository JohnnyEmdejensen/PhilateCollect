using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Entity
{
    public class PublicationCountryCoinLink : BaseEntity
    {
        public long PublicationCountryId { get; set; }
        public long CoinId { get; set; }
    }
}
