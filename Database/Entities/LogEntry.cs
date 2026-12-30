using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class LogEntry
    {
        public int Id { get; set; }
        public DateTime DateTime { get; set; }
        public string Message { get; set; }
    }
}
