using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class ServiceInfo
    {
        public string Name { get; set; }

        public string DisplayName { get; set; }

        public string State { get; set; }

        public string StartMode { get; set; }

        public string PathName { get; set; }

        public string StartName { get; set; }

        public bool Started { get; set; }
    }
}
