using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class Regiune
    {
        public int IdRegiune { get; set; }
        public string DenumireRegiune { get; set; }

        public Regiune (int idRegiune, string denumireRegiune)
        {
            IdRegiune = idRegiune;
            DenumireRegiune = denumireRegiune;
        }

        public Regiune() { }
    }
}
