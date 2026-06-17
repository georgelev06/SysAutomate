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
        private ushort Port { get; set; } = 1883;
        private bool UseSSL { get; set; } = false;
        private bool RequireClientCertificate = false;
        private string ClientCertificate { get; set; } = string.Empty;
        private bool AllowUntrustedSSL { get; set; } = false;

        public MqttClient(string IPAddress = "0.0.0.0", ushort Port = 1883, bool UseSSL = false, bool RequireClientCertificate = false, string ClientCertificate = "", bool AllowUntrustedSSL = false)
        { 
            if (string.IsNullOrWhiteSpace(IPAddress)) 
                throw new ArgumentException("IP Address cannot be null or whitespace.", nameof(IPAddress));
            
            if (Port < 1 || Port > 65535)
                throw new ArgumentOutOfRangeException(nameof(Port), "Port must be between 1 and 65535.");

            if (RequireClientCertificate && string.IsNullOrWhiteSpace(ClientCertificate))
                throw new ArgumentException("Client certificate must be provided if client certificate is required.", nameof(ClientCertificate));

            if (!File.Exists(ClientCertificate))
                throw new FileNotFoundException("Client certificate file not found.", ClientCertificate);

            this.IPAddress = IPAddress;
            this.Port = Port;
            this.RequireClientCertificate = RequireClientCertificate;
            this.ClientCertificate = ClientCertificate;
            this.AllowUntrustedSSL = AllowUntrustedSSL;
        }
    }
}
