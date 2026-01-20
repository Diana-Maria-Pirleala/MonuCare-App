using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class Strada
    {
        public int IdStrada { get; set; }
        public string DenumireStrada { get; set; }
        public Localitate Localitate { get; set; }  

        public Strada(int idStrada, string denumireStrada, Localitate localitate)
        {
            IdStrada = idStrada;
            DenumireStrada = denumireStrada;
            Localitate = localitate;
        }

        public Strada() { }
    }
}
