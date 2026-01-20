using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class Utilizator
    {
        public int IdUtilizator { get; set; }
        public string NumeUtilizator { get; set; }
        public string EmailUtilizator { get; set; }
        public string ParolaUtilizator { get; set; }
        public string NumarTelefon { get; set; }
        public TipUtilizator TipUtilizator { get; set; }
        public string ImagineProfil { get; set; }

        public Utilizator(int idUtilizator, string numeUtilizator, string emailUtilizator, string parolaUtilizator, string numarTelefon, TipUtilizator tipUtilizator)
        {
            IdUtilizator = idUtilizator;
            NumeUtilizator = numeUtilizator;
            EmailUtilizator = emailUtilizator;
            ParolaUtilizator = parolaUtilizator;
            NumarTelefon = numarTelefon;
            TipUtilizator = tipUtilizator;
        }

        public Utilizator() { }
    }
}
