using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PhilateCollect.Entity
{
    public class Supplier : BaseEntity
    {
        [MaxLength(128)]
        public string Name { get; set; } = "";
        [MaxLength(128)]
        public string? Address { get; set; }
        [MaxLength(16)]
        public string? Zipcode { get; set; }
        [MaxLength(128)]
        public string? City { get; set; }
        [MaxLength(1024)]
        public string? Website { get; set; }
        public long? CountryId { get; set; }
    }
}
