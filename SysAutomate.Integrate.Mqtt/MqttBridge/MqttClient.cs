using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SysAutomate.Integrate.Mqtt.MqttBridge
{
    internal class MqttClient
    {
        
        private string Host { get; } = string.Empty;
        private ushort Port { get; } = 1883;
        private int TimeoutMs { get; } = 1000;
        private bool UseSSL { get; } = false;
        private bool RequireClientCertificate { get; } = false;
        private string ClientCertificate { get; } = string.Empty;
        private bool AllowUntrustedSSL { get; } = false;

        private TcpClient? ClientConnection { get; set; } = null;

        private bool HasUsrPwd { get => !string.IsNullOrEmpty(Username) || !string.IsNullOrEmpty(Username); }

        private string Username { get; } = string.Empty;
        private string Password { get; } = string.Empty;

        public Guid ClientId { get; } = Guid.Empty;


        /// <summary>
        /// MQTT Client constructor that initializes the client with the specified parameters.
        /// </summary>
        /// <param name="IPAddress">The hostname or IP address of the MQTT Broker.</param>
        /// <param name="Port">The TCP port number (Usually 1883)</param>
        /// <param name="TimeoutMs">Timeout in milliseconds.</param>
        /// <param name="UseSSL">MQTT Broker using TCP over SSL</param>
        /// <param name="RequireClientCertificate">Does the client require certificate authentication</param>
        /// <param name="ClientCertificate">Location of the client certificate</param>
        /// <param name="AllowUntrustedSSL">Allow Untrusted SSL Certificate for TCP</param> 
        public MqttClient(string IPAddress = "0.0.0.0", ushort Port = 1883, int TimeoutMs = 1000, bool UseSSL = false, bool RequireClientCertificate = false, string ClientCertificate = "", bool AllowUntrustedSSL = false, string Username = "", string Password = "")
        {
            if (string.IsNullOrWhiteSpace(IPAddress))
                throw new ArgumentException("IP Address cannot be null or whitespace.", nameof(IPAddress));

            if (Port < 1 || Port > 65535)
                throw new ArgumentOutOfRangeException(nameof(Port), "Port must be between 1 and 65535.");

            if (RequireClientCertificate && string.IsNullOrWhiteSpace(ClientCertificate))
                throw new ArgumentException("Client certificate must be provided if client certificate is required.", nameof(ClientCertificate));

            if (RequireClientCertificate && !File.Exists(ClientCertificate))
                throw new FileNotFoundException("Client certificate file not found.", ClientCertificate);

            this.Host = IPAddress;
            this.Port = Port;
            this.TimeoutMs = TimeoutMs;
            this.RequireClientCertificate = RequireClientCertificate;
            this.ClientCertificate = ClientCertificate;
            this.AllowUntrustedSSL = AllowUntrustedSSL;



            this.Username = Username;
            this.Password = Password;

            ClientId = Guid.NewGuid();
            ClientConnection = new TcpClient();
        }

        public bool Connect()
        {
            if (HasConnectionAvailable() is (bool, string) SocketConnection && !SocketConnection.Result)
                throw new SocketException(10060, "Connection attempt timed out.");


            if (HasBrokerConnectionAvailable() is (bool, MqttConnectResult) BrokerConnection && !BrokerConnection.Result)
                throw new SocketException(10053, $"Connection attempt refused by the broker. Reason: {BrokerConnection.Reason}");

            return true;    
        }
        public void Disconnect()
        {
            if (ClientConnection == null)
                return;

            if (!ClientConnection.GetStream().Socket.Connected)
                return;

            NetworkStream Stream = ClientConnection.GetStream();

            byte[] packet =
            {
                0xE0,
                0x00 
            };



            Stream.Write(packet, 0, packet.Length);
            Stream.Flush();

            Stream?.Dispose();
            ClientConnection?.Dispose();
        }
        public bool PublishMessage(string Topic, string Payload, bool Retain = false)
        {
            if (string.IsNullOrWhiteSpace(Topic))
                throw new ArgumentException("Topic cannot be empty", nameof(Topic));

            if (string.IsNullOrWhiteSpace(Payload))
                throw new ArgumentException("Payload cannot be empty", nameof(Payload));

            if (Publish(Topic, Payload, Retain) is (MqttPublishResult, string) Result && Result.Result != MqttPublishResult.MQTT_SUCCESS)
                throw new InvalidOperationException($"Failed to publish message. Reason: ({Result.Result}) {Result.Reason}");

            return true;
        }

        private (bool Result, string Reason) HasConnectionAvailable()
        {
            using (TcpClient ClientConnection = new TcpClient())
            {
                if (ClientConnection == null)
                    throw new InvalidOperationException("Client connection is not initialized.");
                IAsyncResult? Result = ClientConnection.BeginConnect(this.Host, this.Port, null, null);
                bool Success = Result.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(this.TimeoutMs));

                if (!Success)
                    return (false, "Connection attempt timed out.");

                ClientConnection.EndConnect(Result);
            }
            return (true,string.Empty);
        }
        private (bool Result, MqttConnectResult Reason) HasBrokerConnectionAvailable()
        {
            if (ClientConnection == null)
                throw new InvalidOperationException("Client connection is not initialized.");

            Task Connection = ClientConnection.ConnectAsync(this.Host, this.Port);

            if (!Connection.Wait(this.TimeoutMs))
                throw new TimeoutException("Connection attempt timed out.");


            if (BrokerConnect() is MqttConnectResult Result)
            {
                if (Result is MqttConnectResult.MQTT_SERVER_UNAVAILABLE or MqttConnectResult.MQTT_UNKNOWN_ERROR)
                    return (false, Result);
                else
                    return (true, Result);
            }
            else
                return (false, MqttConnectResult.MQTT_UNKNOWN_ERROR);
        }
        private (MqttPublishResult Result, string Reason) Publish(string Topic, string Payload, bool Retain)
        {
            if (ClientConnection == null)
                throw new InvalidOperationException("Client connection is not initialized.");

            try
            {
                byte[] Packet = PublishBuilder(Topic, Payload, Retain);

                NetworkStream Stream = ClientConnection.GetStream();

                Stream.Write(Packet, 0, Packet.Length);

                return (MqttPublishResult.MQTT_SUCCESS, string.Empty);
            }
            catch (IOException Exception)
            {
                return (MqttPublishResult.MQTT_CONNECTION_LOST, Exception.Message);
            }
            catch (SocketException Exception)
            {
                return (MqttPublishResult.MQTT_SOCKET_ERROR, Exception.Message);
            }
            catch (Exception Exception)
            {
                return (MqttPublishResult.MQTT_UNKNOWN_ERROR, Exception.Message);
            }
        }
        private MqttConnectResult BrokerConnect()
        {
            if (ClientConnection == null)
                throw new InvalidOperationException("Client connection is not initialized.");

            byte[] ConnectPacket = ConnectionBuilder(MqttVersionFlags.MQTT311, 60);

            NetworkStream Stream = ClientConnection.GetStream();

            Stream.Write(ConnectPacket, 0, ConnectPacket.Length);

            byte[] ResponseBuffer = new byte[4];

            int BytesRead = Stream.Read(ResponseBuffer, 0, ResponseBuffer.Length);
            if (BytesRead != 4)
                throw new InvalidOperationException("Invalid response from broker.");
            if (ResponseBuffer[0] != 0x20)
                throw new InvalidOperationException("Invalid response from broker.");
            return (MqttConnectResult)ResponseBuffer[3];
        }
        private byte[] PublishBuilder(string Topic, string Payload, bool Retain)
        {
            byte[] TopicBytes = EncodeString(Topic);
            byte[] PayloadBytes = Encoding.UTF8.GetBytes(Payload);

            int RemainingLength = TopicBytes.Length + PayloadBytes.Length;

            byte[] Packet = new byte[2 + RemainingLength];

            int PacketIndex = 0;

            Packet[PacketIndex++] = (byte)(Retain ? (byte)MqttPacketType.MQTT_NORETAIN : (byte)MqttPacketType.MQTT_WILLRETAIN);

            Packet[PacketIndex++] = (byte)RemainingLength;

            Buffer.BlockCopy(TopicBytes, 0, Packet, PacketIndex, TopicBytes.Length);

            PacketIndex += TopicBytes.Length;

            Buffer.BlockCopy(PayloadBytes, 0, Packet, PacketIndex, PayloadBytes.Length);

            return Packet;
        }


        private byte[] ConnectionBuilder(MqttVersionFlags ProtocolLevel, ushort KeepAlive = 60)
        {
            byte[] ProtocolName = ProtocolLevel == MqttVersionFlags.MQTT31 ? EncodeString("MQIsdp") : EncodeString("MQTT");

            byte[] ClientIdBytes = EncodeString(this.ClientId.ToString("D"));

            byte[] UsernameBytes = HasUsrPwd ? EncodeString(Username) : Array.Empty<byte>();

            byte[] PasswordBytes = HasUsrPwd ? EncodeString(Password) : Array.Empty<byte>();

            byte ConnectFlags = (byte)MqttConnectFlags.MQTT_CLEAN_SESSION;

            if (HasUsrPwd)
                ConnectFlags |= (byte)(MqttConnectFlags.MQTT_USERNAME_FLAG | MqttConnectFlags.MQTT_PASSWORD_FLAG);

            int PayloadLength = ClientIdBytes.Length + UsernameBytes.Length + PasswordBytes.Length;

            int VariableHeaderLength = ProtocolName.Length + 4;

            if (ProtocolLevel == MqttVersionFlags.MQTT5)
                VariableHeaderLength += 1;

            int RemainingPacketLength = VariableHeaderLength + PayloadLength;

            byte[] Packet = new byte[2 + RemainingPacketLength];

            int PacketIndex = 0;

            Packet[PacketIndex++] = (byte)MqttPacketType.MQTT_CONNECT;
            Packet[PacketIndex++] = (byte)RemainingPacketLength;

            Buffer.BlockCopy(ProtocolName, 0, Packet, PacketIndex, ProtocolName.Length);

            PacketIndex += ProtocolName.Length;

            Packet[PacketIndex++] = (byte)ProtocolLevel;

            Packet[PacketIndex++] = ConnectFlags;

            Packet[PacketIndex++] = (byte)(KeepAlive >> 8);
            Packet[PacketIndex++] = (byte)(KeepAlive & 0xFF);

            if (ProtocolLevel == MqttVersionFlags.MQTT5)
                Packet[PacketIndex++] = 0x00;

            Buffer.BlockCopy(ClientIdBytes, 0, Packet, PacketIndex, ClientIdBytes.Length);

            PacketIndex += ClientIdBytes.Length;

            if (HasUsrPwd)
            {
                Buffer.BlockCopy(UsernameBytes, 0, Packet, PacketIndex, UsernameBytes.Length);

                PacketIndex += UsernameBytes.Length;

                Buffer.BlockCopy(PasswordBytes, 0, Packet, PacketIndex, PasswordBytes.Length);

                PacketIndex += PasswordBytes.Length;
            }

            return Packet;
        }

        internal byte[] EncodeString(string value)
        {
            byte[] Bytes = Encoding.UTF8.GetBytes(value);

            byte[] Result = new byte[Bytes.Length + 2];

            Result[0] = (byte)(Bytes.Length >> 8);
            Result[1] = (byte)(Bytes.Length & 0xFF);

            Buffer.BlockCopy(Bytes, 0, Result, 2, Bytes.Length);

            return Result;
        }

    }
}