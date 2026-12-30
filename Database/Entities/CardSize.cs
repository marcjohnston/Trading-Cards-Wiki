using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class CardSize
    {
        public CardSize()
        {
            CardSetRevisions = new HashSet<CardSetRevision>();
        }

        public int Id { get; set; }
        public string Title { get; set; }
        public double WidthInInches { get; set; }
        public double HeightInInches { get; set; }
        public string OwnerUserId { get; set; }

        public virtual AspNetUser OwnerUser { get; set; }
        public virtual ICollection<CardSetRevision> CardSetRevisions { get; set; }
    }
}
