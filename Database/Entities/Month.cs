using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Month
    {
        public Month()
        {
            Releases = new HashSet<Release>();
        }

        public int Number { get; set; }
        public string Name { get; set; }
        public string Abbreviation { get; set; }

        public virtual ICollection<Release> Releases { get; set; }
    }
}
