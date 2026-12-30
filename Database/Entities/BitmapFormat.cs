using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class BitmapFormat
    {
        public BitmapFormat()
        {
            BitmapFormatNames = new HashSet<BitmapFormatName>();
            Bitmaps = new HashSet<Bitmap>();
        }

        public int Id { get; set; }
        public int? WidthInPixels { get; set; }
        public int? HeightInPixels { get; set; }
        public int? Quality { get; set; }
        public string Description { get; set; }

        public virtual ICollection<BitmapFormatName> BitmapFormatNames { get; set; }
        public virtual ICollection<Bitmap> Bitmaps { get; set; }
    }
}
