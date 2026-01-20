using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class Favorit
    {
        public int IdFavorit { get; set; }
        public DateTime DataAdaugare { get; set; }
        public Monument Monument { get; set; }
        public Utilizator Utilizator { get; set; }

        public Favorit(int idFavorit, Utilizator utilizator, Monument monument, DateTime dataAdaugare)
        {
            IdFavorit = idFavorit;
            Utilizator = utilizator;
            Monument = monument;
            DataAdaugare = dataAdaugare;
        }
    }
}
