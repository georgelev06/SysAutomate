using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Module.Provider
{
    public enum NotifyLevel : byte
    {
        Info = 0x1,
        Warning = 0x2,
        Error = 0x3,
        Critical = 0x4
    }
    public class NotifyEventArgs(string Message, NotifyLevel Level) : EventArgs
    {
        public string Message { get; set; } = Message;
        public NotifyLevel Level { get; set; } = Level;
    }

    public static class NotifyHandler
    {
        public static event EventHandler<NotifyEventArgs>? NotifyEvent;
        public static void NotifyMessage(object Sender, string Message, NotifyLevel Level) => NotifyEvent!.Invoke(Sender, new(Message, Level));
    }
}
