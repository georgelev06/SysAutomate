using System.Reflection;
using SysAutomate.Module.Provider.Handlers;

namespace SysAutomate.Module.Provider
{
    public enum NotifyLevel : byte
    {
        Info = 0x1,
        Warning = 0x2,
        Error = 0x3,
        Critical = 0x4
    }

    public abstract class ProviderBase
    {
        public abstract string ShortTitle { get; }
        public abstract string LongTitle { get; }
        public abstract string Description { get; }
        public abstract string Version { get; }
        protected abstract void Main(params object[] Parameters);
        protected abstract void Initialize(ConfHandlerArgs e);
        protected void Notify(string Message, NotifyLevel Level = NotifyLevel.Info) => NotifyHandler.NotifyMessage(this, Message, Level);
        protected void Publish() => Notify("Module has been published.", NotifyLevel.Info);
        protected PublishHandler Publisher = new PublishHandler();
        public virtual void Tick(params object[] Parameters) => Main(Parameters);
        public virtual void Begin(ConfHandlerArgs e) => Initialize(e);
    }
}
