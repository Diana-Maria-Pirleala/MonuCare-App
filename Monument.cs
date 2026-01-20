using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Interop;

namespace MonuCare_Aplicatia
{
    public class Monument
    {
        public int IdMonument { get; set; }
        public string DenumireMonument { get; set; }
        public string DescriereMonument { get; set; }
        public float Suprafata { get; set; }
        public TipMonument TipMonument {  get; set; }
        public int SituatieActuala { get; set; }
        public int PotentialTuristic { get; set; }
        public int NumarStrada { get; set; }
        public Strada Strada { get; set; }
        public Localitate Localitate { get; set; }
        public Regiune Regiune { get; set; }
        public Utilizator Utilizator { get; set; }
        public DateTime? DataPostare {  get; set; }
        public List<Imagine> Imagini { get; set; }
        public List<Recenzie> Recenzii { get; set; }
        public List<Tag> Taguri { get; set; }
        public double Latitudine { get; set; }
        public double Longitudine { get; set; }

        public Monument(int idMonument, string denumireMonument, string descriereMonument, float suprafata, TipMonument tipMonument, int situatieActuala, int numarStrada, Strada strada, Localitate localitate, Regiune regiune, Utilizator utilizator, DateTime? dataPostare, List<Imagine> imagini = null, List<Recenzie> recenzii = null)
        {
            IdMonument = idMonument;
            DenumireMonument = denumireMonument;
            DescriereMonument = descriereMonument;
            Suprafata = suprafata;
            SituatieActuala = situatieActuala;
            PotentialTuristic = 1;
            NumarStrada = numarStrada;

            Utilizator = utilizator;
            TipMonument = tipMonument;
            Strada = strada;
            Localitate = localitate;
            Regiune = regiune;

            DataPostare = dataPostare;
            Imagini = imagini ?? new List<Imagine>(); 
            Recenzii = recenzii ?? new List<Recenzie>(); 
        }

        public Monument(int idMonument, string denumireMonument, string descriereMonument, float suprafata, TipMonument tipMonument, int situatieActuala, int numarStrada, Strada strada, Localitate localitate, Regiune regiune, Utilizator utilizator, DateTime? dataPostare, double latitudine, double longitudine, List<Imagine> imagini = null, List<Recenzie> recenzii = null)
        {
            IdMonument = idMonument;
            DenumireMonument = denumireMonument;
            DescriereMonument = descriereMonument;
            Suprafata = suprafata;
            SituatieActuala = situatieActuala;
            PotentialTuristic = 1;
            NumarStrada = numarStrada;

            Utilizator = utilizator;
            TipMonument = tipMonument;
            Strada = strada;
            Localitate = localitate;
            Regiune = regiune;

            DataPostare = dataPostare;
            Imagini = imagini ?? new List<Imagine>();
            Recenzii = recenzii ?? new List<Recenzie>();

            Latitudine = latitudine;
            Longitudine = longitudine;
        }

        public string CaleImagine
        {
            get
            {
                return Imagini != null && Imagini.Count > 0 ? Imagini[0].DenumireFisier : null;
            }
        }

        public Monument() { }
    }
}
