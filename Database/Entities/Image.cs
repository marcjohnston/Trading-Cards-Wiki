using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Image
    {
        public Image()
        {
            Bitmaps = new HashSet<Bitmap>();
            CardFaceImages = new HashSet<CardFaceImage>();
            CardSetImages = new HashSet<CardSetImage>();
        }

        public int Id { get; set; }
        public string OriginalFilename { get; set; }
        public string? Text { get; set; }

        public virtual ICollection<Bitmap> Bitmaps { get; set; }
        public virtual ICollection<CardFaceImage> CardFaceImages { get; set; }
        public virtual ICollection<CardSetImage> CardSetImages { get; set; }
    }
}
