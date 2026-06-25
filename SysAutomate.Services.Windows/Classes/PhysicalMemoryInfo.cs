using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class PhysicalMemoryInfo
    {
        public string Manufacturer { get; set; }

        public string PartNumber { get; set; }

        public string SerialNumber { get; set; }

        public string BankLabel { get; set; }

        public ulong Capacity { get; set; }

        public uint Speed { get; set; }

        public uint ConfiguredClockSpeed { get; set; }

        public string MemoryType { get; set; }
    }
}
