using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class TipUtilizator
    {
        public int IdTipUtilizator {  get; set; }
        public string DenumireTipUtilizator { get; set; }

        public TipUtilizator(int idTipUtilizator, string denumireTipUtilizator) 
        {
            IdTipUtilizator = idTipUtilizator;
            DenumireTipUtilizator = denumireTipUtilizator;
        }

        public TipUtilizator() { }
    }
}
