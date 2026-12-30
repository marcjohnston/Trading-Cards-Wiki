using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class CardSet
    {
        public CardSet()
        {
            CardFaceImages = new HashSet<CardFaceImage>();
            CardSetImages = new HashSet<CardSetImage>();
            CardSetRevisions = new HashSet<CardSetRevision>();
        }

        public string Guid { get; set; }
        public int ReleaseId { get; set; }
        public DateTime Created { get; set; }
        public int ImageCount { get; set; }

        public virtual Release Release { get; set; }
        public virtual ICollection<CardFaceImage> CardFaceImages { get; set; }
        public virtual ICollection<CardSetImage> CardSetImages { get; set; }
        public virtual ICollection<CardSetRevision> CardSetRevisions { get; set; }
    }
}
