using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Setting
    {
        public string Name { get; set; }
        public string ShortDescription { get; set; }
        public string LongDescription { get; set; }
        public int DataType { get; set; }
        public int? IntValue { get; set; }
        public DateTime? DateTimeValue { get; set; }
        public string? StringValue { get; set; }
        public bool? BitValue { get; set; }
        public double? FloatValue { get; set; }
        public byte[]? BinaryValue { get; set; }
    }
}
