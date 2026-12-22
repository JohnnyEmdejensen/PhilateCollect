using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PhilateCollect.Client.Wpf.Models
{
    public class SupplierdealView
    {
        public long Id { get; set; }
        public long SupplierId { get; set; }
        public long Purchased { get; set; }
        public double? Price { get; set; }
        public int? Items { get; set; }
        public string? OrderNumber { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? ProductNumber { get; set; }
        public string? Description { get; set; }

        public string? PurchesedFormatted { get; set; }
        public string? Supplier { get; set; }
    }
}
