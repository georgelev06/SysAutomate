using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class OperatingSystemInfo
    {
        public string Caption { get; set; }
        public string Version { get; set; }
        public string BuildNumber { get; set; }
        public string OSArchitecture { get; set; }

        public string CSName { get; set; }

        public ulong TotalVisibleMemorySize { get; set; }
        public ulong FreePhysicalMemory { get; set; }

        public ulong TotalVirtualMemorySize { get; set; }
        public ulong FreeVirtualMemory { get; set; }

        public DateTime InstallDate { get; set; }
        public DateTime LastBootUpTime { get; set; }

        public string SerialNumber { get; set; }
    }
}
