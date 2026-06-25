using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Integrate.Mqtt.MqttBridge
{
    public enum MqttPacketType : byte
    {
        MQTT_CONNECT = 0x10,
        MQTT_DISCONNECT = 0xE0,
        MQTT_NORETAIN = 0x31,
        MQTT_WILLRETAIN = 0x30,
    }

    public enum MqttConnectFlags : byte
    {
        MQTT_CLEAN_SESSION = 0x02,
        MQTT_PASSWORD_FLAG = 0x40,
        MQTT_USERNAME_FLAG = 0x80
    }

    public enum MqttConnectResult
    {
        MQTT_CONNECTION_SUCCESS = 0,
        MQTT_UNSUPPORTED_PROTOCOL_VERSION = 1,
        MQTT_CLIENT_IDENTIFIER_REJECTED = 2,
        MQTT_SERVER_UNAVAILABLE = 3,
        MQTT_BAD_USERNAME_OR_PASSWORD = 4,
        MQTT_NOT_AUTHORIZED = 5,
        MQTT_UNKNOWN_ERROR = 6
    }

    public enum MqttPublishResult
    {
        MQTT_SUCCESS = 0,
        MQTT_CONNECTION_LOST = 1,
        MQTT_SOCKET_ERROR = 2,
        MQTT_UNKNOWN_ERROR = 4
    }

    public enum MqttVersionFlags : byte
    {
        None = 0x00,
        MQTT31 = 0x03,
        MQTT311 = 0x04,
        MQTT5 = 0x05,
    }

}
