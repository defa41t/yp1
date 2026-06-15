using System;
using System.Collections.Generic;
using System.Text;

namespace yp1.Models
{
    public class Bronirovaniya
    {
        public int BronirovaniyaId {  get; set; }
        public DateTime data_broni { get; set; }
        public int stoimost {  get; set; }
        public int PolzovateliId { get; set; }
        public Polzovateli? Polzovateli { get; set; }

    }
}
