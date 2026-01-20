using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class Localitate
    {
        public int IdLocalitate {  get; set; }
        public string DenumireLocalitate { get; set; }
        public Regiune Regiune { get; set; }

        public Localitate (int idLocalitate, string denumireLocalitate, Regiune regiune)
        {
            IdLocalitate = idLocalitate;
            DenumireLocalitate = denumireLocalitate;
            Regiune = regiune;
        }

        public Localitate() { }
    }
}
