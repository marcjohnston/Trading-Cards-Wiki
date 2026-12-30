using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Manufacturer
    {
        public Manufacturer()
        {
            Releases = new HashSet<Release>();
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string OwnerUserId { get; set; }

        public virtual AspNetUser OwnerUser { get; set; }
        public virtual ICollection<Release> Releases { get; set; }
    }
}
