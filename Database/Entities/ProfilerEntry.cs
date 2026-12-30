using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class ProfilerEntry
    {
        public int Id { get; set; }
        public string ProfileName { get; set; }
        public DateTime DateTime { get; set; }
        public int ElapsedTimeInMilliseconds { get; set; }
        public string? AdditionalData { get; set; }
    }
}
