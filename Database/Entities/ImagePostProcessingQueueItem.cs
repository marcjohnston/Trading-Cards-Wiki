using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class ImagePostProcessingQueueItem
    {
        public int Id { get; set; }
        public int ImageId { get; set; }

        public virtual Image Image { get; set; }
    }
}
