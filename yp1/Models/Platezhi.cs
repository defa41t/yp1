using System;
using System.Collections.Generic;
using System.Text;

namespace yp1.Models
{
    public class Platezhi
    {
        public int PlatezhiId {  get; set; }
        public int stoimost {  get; set; }
        public DateTime data_platezha { get; set; }
        public string sposob_oplati { get; set; } = "";
        public int BronirovaniyaId { get; set; }
        public Bronirovaniya? Bronirovaniya { get; set; }

    }
}
