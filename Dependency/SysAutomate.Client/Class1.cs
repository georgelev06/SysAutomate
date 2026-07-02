using SysAutomate.Module;
using SysAutomate.Module.Provider;
using SysAutomate.Module.Provider.Handlers;
using SysAutomate.Module.YamlManager;
public class Program
{
    public static void Main(string[] args)
    {
        NotifyHandler.NotifyEvent += NotifyEvent;

        string ModuleFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Modules");
        ProviderBase[] Providers = ModuleManager.LoadModules(ModuleFolder);
        foreach (ProviderBase Provider in Providers)
        {
            YamlParser.Location = "Configuration.yml";
            if (string.IsNullOrEmpty(Provider.ShortTitle))
                throw new Exception($"Provider {Provider.GetType().FullName} has no ShortTitle defined.");

            ConfHandlerArgs.ConfNestedHandler? ConfigurationArguments = YamlParser.Query(Provider.ShortTitle);

            if (ConfigurationArguments is null)
                continue;

            Provider.Begin(ConfigurationArguments);

            Console.WriteLine($"Loaded Module: {Provider.ShortTitle} (Version: {Provider.Version})");
            while (true)
            {
                Provider.Tick();
                
                var x = Provider.Publisher.Peak();
                Thread.Sleep(400);
            }
        }
    }

    private static void NotifyEvent(object? sender, NotifyEventArgs e)
    {
        if (sender is ProviderBase Provider)
            Console.WriteLine($"[{(NotifyLevel)e.Level}] {Provider.ShortTitle}: {e.Message}");
    }
}