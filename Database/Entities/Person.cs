using System;
using System.Collections.Generic;

namespace TradingCardsWiki.Database.Entities
{
    public partial class Person
    {
        public Person()
        {
            Order = new HashSet<Order>();
        }

        public int Personid { get; set; }
        public string Namefirst { get; set; }
        public string Namelast { get; set; }

        public virtual ICollection<Order> Order { get; set; }
    }
}
