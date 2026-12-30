using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class ReleaseGenre
    {
        public int GenreId { get; set; }
        public int ReleaseId { get; set; }

        public virtual Genre Genre { get; set; }
        public virtual Release Release { get; set; }
    }
}
