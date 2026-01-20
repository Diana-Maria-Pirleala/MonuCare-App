using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class Conversatie
    {
        public int IdConversatie {  get; set; }
        public Utilizator Expeditor { get; set; }
        public Utilizator Destinatar { get; set; }
        public Monument Monument { get; set; }
        public bool EsteStearsa { get; set; }

        public Conversatie(int idConversatie, Utilizator expeditor, Utilizator destinatar, Monument monument)
        {
            IdConversatie = idConversatie;
            Expeditor = expeditor;
            Destinatar = destinatar;
            Monument = monument;
        }

        public Conversatie () { }   
    }
}
