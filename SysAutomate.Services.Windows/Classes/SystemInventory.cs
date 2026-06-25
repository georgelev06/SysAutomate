using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class SystemInventory
    {
        public OperatingSystemInfo OperatingSystem { get; set; }

        public List<ProcessorInfo> Processors { get; set; } = new();

        public List<PhysicalMemoryInfo> PhysicalMemory { get; set; } = new();

        public BaseBoardInfo BaseBoard { get; set; }

        public BiosInfo Bios { get; set; }

        public List<DiskDriveInfo> DiskDrives { get; set; } = new();

        public List<LogicalDiskInfo> LogicalDisks { get; set; } = new();

        public List<VideoControllerInfo> VideoControllers { get; set; } = new();

        public List<NetworkAdapterConfigurationInfo> NetworkAdapters { get; set; } = new();

        public ComputerSystemInfo ComputerSystem { get; set; }

        public List<UserAccountInfo> UserAccounts { get; set; } = new();

        public List<ServiceInfo> Services { get; set; } = new();

        public List<ProcessInfo> Processes { get; set; } = new();
    }
}
