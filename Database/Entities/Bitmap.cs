using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Bitmap
    {
        public int Id { get; set; }
        public int ImageId { get; set; }
        public int FileContentId { get; set; }
        public int ActualWidthInPixels { get; set; }
        public int ActualHeightInPixels { get; set; }
        public int FileContentLength { get; set; }
        public string ContentType { get; set; }
        public bool PostProcessed { get; set; }
        public int? BitmapFormatId { get; set; }

        public virtual BitmapFormat BitmapFormat { get; set; }
        public virtual FileContent FileContent { get; set; }
        public virtual Image Image { get; set; }
    }
}
