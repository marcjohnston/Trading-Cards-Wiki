using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class CardSetChecklist
    {
        public int ChecklistId { get; set; }
        public int CardSetRevisionId { get; set; }

        public virtual CardSetRevision CardSetRevision { get; set; }
        public virtual Checklist Checklist { get; set; }
    }
}
