using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class CardSetImage
    {
        public int ImageId { get; set; }
        public string CardSetGuid { get; set; }
        public string Filename { get; set; }

        public virtual CardSet CardSet { get; set; }
        public virtual Image Image { get; set; }
    }
}
