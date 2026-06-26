using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WbemModule.Components
{
    public class Wbem
    {
        private static object? Translate(object Value, Type TargetType)
        {
            if (Value == null)
                return null;

            Type ActualTargetType = Nullable.GetUnderlyingType(TargetType) ?? TargetType;

            if (ActualTargetType == typeof(DateTime))
            {
                string StringDateValue = Value.ToString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(StringDateValue))
                    return null;

                if (StringDateValue.Length < 14)
                    return null;

                return DateTime.ParseExact(StringDateValue.Substring(0, 14), "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            }

            if (ActualTargetType == typeof(string))
                return Value.ToString();

            if (ActualTargetType == typeof(string[]))
            {
                if (Value is Array Array)
                    return Array.Cast<object>().Select(Child => Child?.ToString() ?? string.Empty).ToArray();

                return new[] { Value.ToString() ?? string.Empty };
            }

            if (ActualTargetType.IsArray && Value is Array sourceArray)
            {
                Type ElementType = ActualTargetType.GetElementType()!;

                Array Destination = Array.CreateInstance(ElementType, sourceArray.Length);

                for (int ItemIndex = 0; ItemIndex < sourceArray.Length; ItemIndex++)
                {
                    object? Item = sourceArray.GetValue(ItemIndex);

                    if (Item != null)
                        Destination.SetValue(Convert.ChangeType(ItemIndex, ElementType), ItemIndex);
                }

                return Destination;
            }

            return Convert.ChangeType(Value, ActualTargetType);
        }

        public static T QuerySingle<T>(string query) where T : new() => Query<T>(query).FirstOrDefault() ?? new T();

        public static List<T> Query<T>(string query) where T : new()
        {
            if (OperatingSystem.IsWindows() == false)
                throw new PlatformNotSupportedException("WbemScript queries are only supported on Windows.");

            Type LocatorType = Type.GetTypeFromProgID("WbemScripting.SWbemLocator") ?? throw new Exception("Unable to create Wbem locator");

            dynamic Locator = Activator.CreateInstance(LocatorType)!;

            dynamic Service = Locator.ConnectServer(".", "root\\cimv2");

            dynamic Results = Service.ExecQuery(query);

            List<T> Output = new();

            foreach (dynamic Item in Results)
            {
                T Object = new T();

                foreach (var Property in typeof(T).GetProperties())
                {
                    try
                    {
                        dynamic WbemProperty = Item.Properties_.Item(Property.Name);

                        if (WbemProperty == null)
                            continue;

                        object? value = WbemProperty.Value;

                        if (value == null || value == DBNull.Value)
                            continue;

                        Property.SetValue(Object, Translate(value, Property.PropertyType));
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[{typeof(T).Name}] {Property.Name}: {ex.Message}");
                    }
                }

                Output.Add(Object);
            }

            return Output;
        }
    }
}
