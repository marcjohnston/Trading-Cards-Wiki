using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class CardChecklist
    {
        public int ChecklistId { get; set; }
        public int CardId { get; set; }

        public virtual Card Card { get; set; }
        public virtual Checklist Checklist { get; set; }
    }
}
