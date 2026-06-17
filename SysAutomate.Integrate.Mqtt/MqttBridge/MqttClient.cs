using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Integrate.Mqtt.MqttBridge
{
    internal class MqttClient
    {
        private string IPAddress { get; set; } = string.Empty;
        private ushort IPPort { get; set; } = 1883;
        private bool UseSSL { get; set; } = false;
        private bool RequireClientSSL = false;
        private string PathClientSSL { get; set; } = string.Empty;
        private bool AllowUntrustedSSL { get; set; } = false;

        public MqttClient(string IPAddress, )
        { 
        
        }
    }
}
