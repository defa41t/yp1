using System;
using System.Collections.Generic;
using System.Text;

namespace yp1.Models
{
    public class Polzovateli
    {
        public int PolzovateliId {  get; set; }
        public string FIO { get; set; } = "";
        public string pochta { get; set; } = "";
        public string telefon { get; set; } = "";

    }
}
