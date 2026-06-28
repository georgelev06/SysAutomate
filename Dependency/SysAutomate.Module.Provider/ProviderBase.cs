using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using SysAutomate.Module.Provider.Handlers;

namespace SysAutomate.Module.Provider
{
    public abstract class ProviderBase
    {

        public abstract string ShortTitle { get; }
        public abstract string LongTitle { get; }
        public abstract string Description { get; }
        public abstract string Version { get; }
        public virtual Guid GUID => new(SHA256.HashData(Encoding.UTF8.GetBytes($"{ShortTitle}-{LongTitle}-{Version}"))[..16]);
        protected abstract void Main(params object[] Parameters);
        protected abstract void Initialize(ConfHandlerArgs e);
        protected void Notify(string Message, NotifyLevel Level = NotifyLevel.Info) => NotifyHandler.NotifyMessage(this, Message, Level);
        protected void Publish(object MetricData) => Publisher.Add(MetricData);
        private protected PublishHandler Publisher { get; } = null!;
        public virtual void Tick(params object[] Parameters) => Main(Parameters);
        public virtual void Begin(ConfHandlerArgs e) => Initialize(e);
        protected ProviderBase() => Publisher = new(this);
    }
}
