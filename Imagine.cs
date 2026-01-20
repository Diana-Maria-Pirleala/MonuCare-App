using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;

namespace MonuCare_Aplicatia
{
    public class Imagine
    {
        public int IdImagine { get; set; }
        public Monument Monument { get; set; }
        public string DenumireFisier { get; set; }

        public Imagine(int idImagine, Monument monument, string denumireFisier)
        {
            IdImagine = idImagine;
            Monument = monument;
            DenumireFisier = denumireFisier;
        }

        public Imagine() { }
    }
}
