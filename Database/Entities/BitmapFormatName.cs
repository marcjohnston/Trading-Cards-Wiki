using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class BitmapFormatName
    {
        public string Name { get; set; }
        public int? BitmapFormatId { get; set; }

        public virtual BitmapFormat BitmapFormat { get; set; }
    }
}
