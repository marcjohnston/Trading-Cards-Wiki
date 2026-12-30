using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Genre
    {
        public Genre()
        {
            ReleaseGenres = new HashSet<ReleaseGenre>();
        }

        public int Id { get; set; }
        public string Title { get; set; }
        public string OwnerUserId { get; set; }

        public virtual AspNetUser OwnerUser { get; set; }
        public virtual ICollection<ReleaseGenre> ReleaseGenres { get; set; }
    }
}
