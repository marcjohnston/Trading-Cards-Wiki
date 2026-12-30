using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Parallel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int CardSetRevisionId { get; set; }

        public virtual CardSetRevision CardSetRevision { get; set; }
    }
}
