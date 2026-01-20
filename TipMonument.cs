using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class TipMonument
    {
        public int IdTipMonument {  get; set; }
        public string DenumireTipMonument { get; set; }
        
        public TipMonument (int idTipMonument, string denumireTipMonument)
        {
            IdTipMonument = idTipMonument;
            DenumireTipMonument = denumireTipMonument;
        }

        public TipMonument() { }
    }
}
