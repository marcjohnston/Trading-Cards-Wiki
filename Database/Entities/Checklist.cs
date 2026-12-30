using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Checklist
    {
        public Checklist()
        {
            CardChecklists = new HashSet<CardChecklist>();
            CardSetChecklists = new HashSet<CardSetChecklist>();
        }

        public int Id { get; set; }
        public string LotName { get; set; }
        public int Quantity { get; set; }
        public decimal? Cost { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public string? Grade { get; set; }
        public decimal? AskValue { get; set; }
        public string? Notes { get; set; }
        public string UserId { get; set; }

        public virtual AspNetUser User { get; set; }
        public virtual ICollection<CardChecklist> CardChecklists { get; set; }
        public virtual ICollection<CardSetChecklist> CardSetChecklists { get; set; }
    }
}
