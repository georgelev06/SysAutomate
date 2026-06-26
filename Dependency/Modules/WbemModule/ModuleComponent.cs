using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SysAutomate.Module.Provider;
using WbemModule.Components.Classes;

namespace SysAutomate.Services.Windows
{
    public class ModuleComponent : ProviderBase
    {
        public override string ShortTitle => "WMI-WBEM";
        public override string LongTitle => "Windows Management Instrumentation (WMI) Module";
        public override string Description => "WbemModule is built to communicate with the Windows Management Instrumentation (WMI) over the SWbemLocator wrapper.";
        public override string Version => "1.0.1";

        public ModuleComponent() 
        { 
            Notify("WbemModule is not fully implemented yet.", NotifyLevel.Warning);
        }
        protected override void Initialize(params object[] Parameters)
        {
            foreach (dynamic Configuration in Parameters)
            {
                Notify($"{Configuration.Key} has the following Componen");
            }
            throw new NotImplementedException();
        }
        protected override void Main(params object[] Parameters)
        {
            var inventory = new SystemInventory
            {
                OperatingSystem = WbemModule.Components.Wbem.QuerySingle<OperatingSystemInfo>("SELECT * FROM Win32_OperatingSystem"),
            };
        }


    }
}
