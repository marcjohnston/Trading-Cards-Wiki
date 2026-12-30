using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Order
    {
        public int Orderid { get; set; }
        public int Personid { get; set; }
        public DateTime? Orderdatetime { get; set; }

        public virtual Person Person { get; set; }
    }
}
