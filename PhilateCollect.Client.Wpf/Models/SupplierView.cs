using System;
using System.Collections.Generic;
using System.Text;

namespace PhilateCollect.Client.Wpf.Models
{
    public class SupplierView
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
        public string? Address { get; set; }
        public string? Zipcode { get; set; }
        public string? City { get; set; }
        public long? CountryId { get; set; }

        public string Country { get; set; } = "";
        }
}
