using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Entity
{
    public class SupplierDeals : BaseEntity
    {
        public long SupplierId { get; set; }
        public long Purchased { get; set; }
        public double? Price { get; set; }
        public int? Items { get; set; }
    }
}
