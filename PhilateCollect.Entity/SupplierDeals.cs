using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PhilateCollect.Entity
{
    public class SupplierDeals : BaseEntity
    {
        public long SupplierId { get; set; }
        public long Purchased { get; set; }
        public double? Price { get; set; }
        public int? Items { get; set; }
        [MaxLength(16)]
        public string? OrderNumber { get; set; }
        [MaxLength(16)]
        public string? InvoiceNumber { get; set; }
        [MaxLength(16)]
        public string? ProductNumber { get; set; }
        [MaxLength(1024)]
        public string? Description { get; set; }
        public bool IsVisible { get; set; }

        [NotMapped]
        public string? PurchesedFormatted { get; set; }
    }
}
