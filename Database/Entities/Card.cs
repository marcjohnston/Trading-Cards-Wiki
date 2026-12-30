using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Card
    {
        public Card()
        {
            CardChecklists = new HashSet<CardChecklist>();
            CardSetRevisions = new HashSet<CardSetRevision>();
        }

        public int Id { get; set; }
        public int CardSetRevisionId { get; set; }
        public string Number { get; set; }
        public string? EBayKeywords { get; set; }
        public string Title { get; set; }
        public string Notes { get; set; }
        public int SortIndex { get; set; }
        public int FrontFaceId { get; set; }
        public int BackFaceId { get; set; }
        public bool FlippedOrientation { get; set; }
        public bool TitleIsFrontCaption { get; set; }
        public string Guid { get; set; }

        public virtual CardFace BackFace { get; set; }
        public virtual CardSetRevision CardSetRevision { get; set; }
        public virtual CardFace FrontFace { get; set; }
        public virtual ICollection<CardChecklist> CardChecklists { get; set; }
        public virtual ICollection<CardSetRevision> CardSetRevisions { get; set; }
    }
}
