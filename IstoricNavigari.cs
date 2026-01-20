using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class IstoricNavigari
    {
        public int IdIstoric {  get; set; }
        public DateTime DataNavigare { get; set; }

        public Monument Monument { get; set; }
        public Utilizator Utilizator { get; set; }

        public IstoricNavigari(int idIstoric, DateTime dataNavigare, Monument monument, Utilizator utilizator)
        {
            IdIstoric = idIstoric;
            DataNavigare = dataNavigare;
            Monument = monument;
            Utilizator = utilizator;
        }
    }
}
