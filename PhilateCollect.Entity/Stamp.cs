using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace PhilateCollect.Entity
{
    public class Stamp : BaseEntity
    {
        public long CatalogId { get; set; }
        public long PublicationCountryId { get; set; }
        public long Issued { get; set; }
        [MaxLength(16)]
        public string? NumberPrefix { get; set; }
        [MaxLength(16)]
        public string Number { get; set; } = "";
        [MaxLength(16)]
        public string? NumberSuffix { get; set; }
        public long CategoryId { get; set; }
        [MaxLength(16)]
        public string FaceValue { get; set; } = "";
        public long? CoinId { get; set; }
        [MaxLength(1024)]
        public string Design { get; set; } = "";
        public long? ColorId { get; set; }
        public long? ImperforationHId { get; set; }
        public long? ImperforationVId { get; set; }
        public long? TopicId { get; set; }
        public int? Height { get; set; }
        public int? Width { get; set; }
        public long? ClassId { get; set; }
        public long? TypeId { get; set; }
        [MaxLength(4096)]
        public string? Description { get; set; }
        [MaxLength(1024)]
        public string? Motive { get; set; }

        [NotMapped]
        public string FormattetIssued { get; set; } = "";
    }
}
