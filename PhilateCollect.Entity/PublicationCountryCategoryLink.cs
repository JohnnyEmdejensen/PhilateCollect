using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Entity
{
    public class PublicationCountryCategoryLink : BaseEntity
    {
        public long PublicationCountryId { get; set; }
        public long CategoryId { get; set; }

    }
}
