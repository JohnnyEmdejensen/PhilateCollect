using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PhilateCollect.Entity
{
    public class PublicationCountry : BaseKeyValue
    {
        [MaxLength(512)]
        public string? OnlineUrl { get; set; }
        public long CountryId { get; set; }
    }
}
