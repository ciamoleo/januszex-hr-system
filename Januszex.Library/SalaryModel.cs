using System;
using System.Collections.Generic;
using System.Text;

namespace Januszex.Library
{
    public class SalaryModel
    {
        public int IdTransakcji { get; set; }
        public int IdPracownika { get; set; }
        public int WymiarGodzin { get; set; }
        public DateTime DataWyplaty { get; set; }
        public decimal KwotaDoWyplaty { get; set; }
    }
}
