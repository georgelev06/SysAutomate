using System.Collections.Generic;
using SysAutomate.Module.Provider;
using SysAutomate.Module.Provider.Handlers;
using WbemModule.Components;

namespace WbemModule
{

    public class ModuleComponent : ProviderBase
    {
        public override string ShortTitle { get; } = "WMI-WBEM";
        public override string LongTitle => "Windows Management Instrumentation (WMI) Module";
        public override string Description => "WbemModule is built to communicate with the Windows Management Instrumentation (WMI) over the SWbemLocator wrapper.";
        public override string Version => "1.0.1";

        private protected List<WbemComponent> WbemComponents = new List<WbemComponent>();

        public ModuleComponent() 
        { 
            Notify("WbemModule is not fully implemented yet.", NotifyLevel.Warning);
        }
        protected override void Initialize(ConfHandlerArgs e)
        {
            if (e == null)
                return;
            if (e is ConfHandlerArgs.ConfNestedHandler RootConfiguration)
                foreach (ConfHandlerArgs.ConfNestedHandler WbemEntryPoint in RootConfiguration)
                {
                    string? Name = WbemEntryPoint.Key.ToString();
                    string? Location = WbemEntryPoint.Where(WbemModule => WbemModule.Key.ToLower() == "location").FirstOrDefault()?.Value.ToString();
                    string? OverrideWQI = WbemEntryPoint.Where(WbemModule => WbemModule.Key.ToLower() == "overridewqi").FirstOrDefault()?.Value.ToString();

                    if (Location is null && OverrideWQI is null)
                        throw new ArgumentNullException("Missing definition of Location or OverrideWQI");
                    WbemComponent ResultWbemComponent = new WbemComponent(Name,Location,OverrideWQI);
                    foreach (ConfHandlerArgs[] WbemComponents in WbemEntryPoint.Where(WbemQuery => (WbemQuery.Key == "Objects" && WbemQuery is ConfHandlerArgs.ConfNestedHandler Query) ? (Query.Length > 0 ? true : false) : false).Select(WbemQuery => WbemQuery.Value))
                    {
                        foreach (ConfHandlerArgs.ConfNestedHandler WbemComponent in WbemComponents)
                        {
                            string ObjectName = WbemComponent.Key.ToString();
                            string? ObjectClass = WbemComponent.Where(WbemComponentOptions => WbemComponentOptions.Key.ToLower() == "object").FirstOrDefault()?.Value.ToString();
                            string? StringType = WbemComponent.Where(WbemComponentOptions => WbemComponentOptions.Key.ToLower() == "type").FirstOrDefault()?.Value.ToString();
                            if (String.IsNullOrWhiteSpace(ObjectClass))
                                throw new ArgumentNullException($"Object class has not been defined for the object '{ObjectName}'");
                            if (!Enum.TryParse<ObjectType>(StringType, true, out ObjectType ObjectType))
                                throw new ArgumentNullException($"Type has not been defined for the object '{ObjectName}'");

                            ResultWbemComponent.QueryPairs.Add(ObjectName, (Object: ObjectClass, Type: ObjectType));
                        }
                    }
                    WbemComponents.Add(ResultWbemComponent);
                }

        }
        protected override void Main(params object[] Parameters)
        {
            List<List<Dictionary<string, object?>>> GroupedPairs = new();
            foreach (WbemComponent WbemComponent in WbemComponents)
                GroupedPairs.Add(Wbem.Query(WbemComponent.BuildQuery(), WbemComponent.ToFields()));

            Publish(GroupedPairs);
            
        }


    }
}
