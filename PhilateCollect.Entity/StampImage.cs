using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Entity
{
    public class StampImage : BaseEntity
    {
        public long StampId { get; set; }
        public byte[]? SearchingImage { get; set; }
        public byte[]? DisplayImage { get; set; }
    }
}
