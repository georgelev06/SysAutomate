using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class ComputerSystemInfo
    {
        public string Manufacturer { get; set; }

        public string Model { get; set; }

        public string Name { get; set; }

        public string UserName { get; set; }

        public ulong TotalPhysicalMemory { get; set; }

        public uint NumberOfProcessors { get; set; }

        public uint NumberOfLogicalProcessors { get; set; }

        public string Domain { get; set; }
    }
}
