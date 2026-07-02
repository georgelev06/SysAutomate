using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using SysAutomate.Module.Provider;
using SysAutomate.Module.Provider.Handlers;

namespace SysAutomate.Module
{
    
    public class ModuleManager
    {
        public static ProviderBase[] LoadModules(string ModuleFolder)
        {
            List<ProviderBase> Providers = new();

            if (!Directory.Exists(ModuleFolder))
                return Providers.ToArray();

            foreach (string File in Directory.GetFiles(ModuleFolder, "*.dll"))
            {
                try
                {
                    Assembly Assembly = Assembly.LoadFrom(File);

                    IEnumerable<Type> Types = Assembly.GetTypes().Where(Type =>!Type.IsAbstract && typeof(ProviderBase).IsAssignableFrom(Type));

                    foreach (Type Type in Types)
                        if (Activator.CreateInstance(Type) is ProviderBase Provider)
                            Providers.Add(Provider);
                }
                catch (Exception Ex)
                {
                    Console.WriteLine($"Failed loading {File}: {Ex.Message}");
                }
            }

            return Providers.ToArray();
        }
    }
}
