using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class DiskDriveInfo
    {
        public string Model { get; set; }

        public string Manufacturer { get; set; }

        public string SerialNumber { get; set; }

        public string InterfaceType { get; set; }

        public string MediaType { get; set; }

        public ulong Size { get; set; }

        public string FirmwareRevision { get; set; }

        public string PNPDeviceID { get; set; }
    }
}
