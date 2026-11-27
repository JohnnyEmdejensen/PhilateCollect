using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Entity
{
    public class Stock : BaseEntity
    {
        public long StampId { get; set; }
        public int Quantity { get; set; }
        public long ConditionId { get; set; }
        public long LocationId { get; set; }
        public long? SupplierDealId { get; set; }
    }
}
