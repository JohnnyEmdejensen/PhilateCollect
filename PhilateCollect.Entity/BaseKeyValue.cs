using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PhilateCollect.Entity
{
    public class BaseKeyValue : BaseEntity
    {
        [MaxLength(32)]
        public string Key { get; set; } = "";
        [MaxLength(128)]
        public string Value { get; set; } = "";
        [MaxLength(128)]
        public string UKValue { get; set; } = "";
        public int Sort { get; set; }
    }
}
