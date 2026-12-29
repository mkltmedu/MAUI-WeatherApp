using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectOne.Model
{
    //This class was created using jsonutils.com (Converts JSON files to C# classes)
    public class City
    {
        public int Version { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int Rank { get; set; }
        public string LocalizedName { get; set; } = string.Empty;
        public Area Country { get; set; } = new Area();
        public Area AdministrativeArea { get; set; } = new Area();
    }
}
