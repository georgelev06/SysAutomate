using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class BiosInfo
    {
        public string Manufacturer { get; set; }

        public string Name { get; set; }

        public string Version { get; set; }

        public string SerialNumber { get; set; }

        public DateTime ReleaseDate { get; set; }

        public string SMBIOSBIOSVersion { get; set; }
    }
}
