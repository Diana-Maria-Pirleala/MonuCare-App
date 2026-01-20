using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class Recenzie
    {
        public int IdRecenzie { get; set; }
        public Utilizator Utilizator { get; set; }
        public string NumeUtilizator { get; set; }
        public int IdMonument { get; set; }
        public int NumarNota { get; set; }
        public string TextRecenzie { get; set; }
        public DateTime DataRecenziei { get; set; }
        public Monument Monument { get; set; }

        public Recenzie(int idRecenzie, Utilizator utilizator, string numeUtilizator, int idMonument, int numarNota, string textRecenzie, DateTime dataRecenziei, Monument monument)
        {
            IdRecenzie = idRecenzie;
            Utilizator = utilizator;
            NumeUtilizator = numeUtilizator;
            IdMonument = idMonument;
            NumarNota = numarNota;
            TextRecenzie = textRecenzie;
            DataRecenziei = dataRecenziei;
            Monument = monument;
        }

        public Recenzie() { }
    }
}
