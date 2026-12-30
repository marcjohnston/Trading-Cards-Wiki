using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Year
    {
        public Year()
        {
            Releases = new HashSet<Release>();
        }

        public int Number { get; set; }

        public virtual ICollection<Release> Releases { get; set; }
    }
}
