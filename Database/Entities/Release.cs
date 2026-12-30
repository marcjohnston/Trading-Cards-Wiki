using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Release
    {
        public Release()
        {
            CardSets = new HashSet<CardSet>();
            ReleaseGenres = new HashSet<ReleaseGenre>();
        }

        public int Id { get; set; }
        public string Title { get; set; }
        public string Comments { get; set; }
        public int? ManufacturerId { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }
        public int? Day { get; set; }
        public string OwnerUserId { get; set; }

        public virtual Day? DayNavigation { get; set; }
        public virtual Manufacturer? Manufacturer { get; set; }
        public virtual Month? MonthNavigation { get; set; }
        public virtual AspNetUser OwnerUser { get; set; }
        public virtual Year? YearNavigation { get; set; }
        public virtual ICollection<CardSet> CardSets { get; set; }
        public virtual ICollection<ReleaseGenre> ReleaseGenres { get; set; }
    }
}
