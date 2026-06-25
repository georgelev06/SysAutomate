using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class ProcessInfo
    {
        public string Name { get; set; }

        public uint ProcessId { get; set; }

        public uint ParentProcessId { get; set; }

        public ulong WorkingSetSize { get; set; }

        public ulong VirtualSize { get; set; }

        public uint ThreadCount { get; set; }

        public string ExecutablePath { get; set; }

        public string CommandLine { get; set; }
    }
}
