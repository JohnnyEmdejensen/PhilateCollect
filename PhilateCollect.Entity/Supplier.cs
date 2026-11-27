using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Entity
{
    public class Supplier : BaseEntity
    {
        public string Name { get; set; } = "";
        public string? Address { get; set; } 
        public string? Zipcode { get; set; }
        public string? City { get; set; }
        public long? CountryId { get; set; }
    }
}
