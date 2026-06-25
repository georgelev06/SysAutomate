using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class NetworkAdapterConfigurationInfo
    {
        public string Description { get; set; }

        public string MACAddress { get; set; }

        public string[] IPAddress { get; set; }

        public string[] IPSubnet { get; set; }

        public string[] DefaultIPGateway { get; set; }

        public string[] DNSServerSearchOrder { get; set; }

        public bool DHCPEnabled { get; set; }

        public string DHCPServer { get; set; }
    }
}
