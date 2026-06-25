using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class LogicalDiskInfo
    {
        public string DeviceID { get; set; }

        public string VolumeName { get; set; }

        public string FileSystem { get; set; }

        public ulong Size { get; set; }

        public ulong FreeSpace { get; set; }

        public string DriveType { get; set; }
    }
}
