using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class CardSetRevision
    {
        public CardSetRevision()
        {
            CardSetChecklists = new HashSet<CardSetChecklist>();
            Cards = new HashSet<Card>();
            Parallels = new HashSet<Parallel>();
        }

        public int Id { get; set; }
        public string Title { get; set; }
        public int? NumberOfCards { get; set; }
        public int NumberOfFrontFrames { get; set; }
        public int NumberOfBackFrames { get; set; }
        public string Numbering { get; set; }
        public int? DefaultCardIndex { get; set; }
        public int? CardSizeId { get; set; }
        public bool AutoNumber { get; set; }
        public string AutoNumberFormat { get; set; }
        public string EdgeColor { get; set; }
        public int ThicknessInPoints { get; set; }
        public int SortOrder { get; set; }
        public int CardCount { get; set; }
        public int? DefaultCardId { get; set; }
        public string CardSetGuid { get; set; }
        public DateTime? Expired { get; set; }
        public DateTime Created { get; set; }

        public virtual CardSet CardSet { get; set; }
        public virtual CardSize CardSize { get; set; }
        public virtual Card? DefaultCard { get; set; }
        public virtual ICollection<CardSetChecklist> CardSetChecklists { get; set; }
        public virtual ICollection<Card> Cards { get; set; }
        public virtual ICollection<Parallel> Parallels { get; set; }
    }
}
