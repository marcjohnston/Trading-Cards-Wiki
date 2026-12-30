using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class CardFaceImage
    {
        public CardFaceImage()
        {
            CardFaces = new HashSet<CardFace>();
        }

        public int Id { get; set; }
        public int ImageId { get; set; }
        public int CardFaceId { get; set; }
        public int FrameIndex { get; set; }
        public string CardSetGuid { get; set; }
        public string Filename { get; set; }

        public virtual CardFace CardFace { get; set; }
        public virtual CardSet CardSet { get; set; }
        public virtual Image Image { get; set; }
        public virtual ICollection<CardFace> CardFaces { get; set; }
    }
}
