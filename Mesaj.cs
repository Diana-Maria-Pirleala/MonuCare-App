using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class Mesaj
    {
        public int IdMesaj {  get; set; }
        public Conversatie Conversatie { get; set; }
        public Utilizator Expeditor { get; set; }
        public string ContinutMesaj { get; set; }
        public DateTime DataTrimitere { get; set; }

        public Mesaj(int idMesaj, Conversatie conversatie, Utilizator expeditor, string continutMesaj, DateTime dataTrimitere)
        {
            IdMesaj = idMesaj;
            Conversatie = conversatie;
            Expeditor = expeditor;
            ContinutMesaj = continutMesaj;
            DataTrimitere = dataTrimitere;
        }
    }
}
