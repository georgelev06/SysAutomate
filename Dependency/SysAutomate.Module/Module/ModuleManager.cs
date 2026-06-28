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
    public class Program
    {
        public static void Main(string[] args)
        {
            NotifyHandler.NotifyEvent += (sender, e) =>
            {
                if (sender is ProviderBase Provider)
                    Console.WriteLine($"[{(NotifyLevel)e.Level}] {Provider.ShortTitle}: {e.Message}");
            };
            string ModuleFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Modules");
            ProviderBase[] Providers = ModuleManager.LoadModules(ModuleFolder);
            foreach (ProviderBase Provider in Providers)
            {
                YamlManager.YamlParser.Location = "Configuration.yml";
                ConfHandlerArgs? ConfigurationArguments = ConfHandlerArgs.ImportFromNestedKeyValue(YamlManager.YamlParser.Query("Wbem"));
                if (ConfigurationArguments is not null)
                    Provider.Begin(ConfigurationArguments);
                Console.WriteLine($"Loaded Module: {Provider.ShortTitle} (Version: {Provider.Version})");
                while (true)
                {
                    Provider.Tick();

                    Console.WriteLine($"Execution of {Provider.ShortTitle} completed. Press 'q' to quit or any other key to run again.");
                    if (Console.ReadKey().KeyChar == 'q')
                        break;
                }
            }
        }
    }
    internal class ModuleManager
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
