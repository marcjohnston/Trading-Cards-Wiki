using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class FileContent
    {
        public FileContent()
        {
            Bitmaps = new HashSet<Bitmap>();
        }

        public int Id { get; set; }
        public string ContentType { get; set; }
        public byte[] Data { get; set; }

        public virtual ICollection<Bitmap> Bitmaps { get; set; }
    }
}
