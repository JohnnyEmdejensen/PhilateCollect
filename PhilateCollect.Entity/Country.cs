using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PhilateCollect.Entity
{
    public class Country : BaseEntity
    {
        [MaxLength(128)]
        public string Name { get; set; } = "";
        [MaxLength(8)]
        public string? IsoCode { get; set; }
        public int? Number { get; set; }
        public byte[]? FlagImage { get; set; }
        public long ContinentId { get; set; }
    }
}
