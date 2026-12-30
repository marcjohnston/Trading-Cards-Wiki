using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class CardFace
    {
        public CardFace()
        {
            CardBackFace = new HashSet<Card>();
            CardFaceImages = new HashSet<CardFaceImage>();
            CardFrontFace = new HashSet<Card>();
        }

        public int Id { get; set; }
        public string Caption { get; set; }
        public int? DefaultCardFaceImageId { get; set; }
        public int? DefaultFrameIndex { get; set; }

        public virtual CardFaceImage? DefaultCardFaceImage { get; set; }
        public virtual ICollection<Card> CardBackFace { get; set; }
        public virtual ICollection<CardFaceImage> CardFaceImages { get; set; }
        public virtual ICollection<Card> CardFrontFace { get; set; }
    }
}
