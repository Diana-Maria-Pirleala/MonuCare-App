using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MonuCare_Aplicatia
{
    public class Tag
    {
        public int IdTag { get; set; }
        public string DenumireTag { get; set; }
        public string DescriereTag {  get; set; } 

        public Tag(int idTag, string denumireTag, string descriere) 
        {
            IdTag = idTag;
            DenumireTag = denumireTag;
            DescriereTag = descriere;
        }

        public Tag() { }

        public override string ToString()
        {
            return "#" + DenumireTag;
        }
    }
}
