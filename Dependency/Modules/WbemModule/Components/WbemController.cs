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
        public static List<Dictionary<string, object?>> Query(string query, params (string Name, string QueryName, ObjectType Type)[] Fields)
        {
            if (!OperatingSystem.IsWindows())
                throw new PlatformNotSupportedException("WbemScript queries are only supported on Windows.");

            Type LocatorType = Type.GetTypeFromProgID("WbemScripting.SWbemLocator")?? throw new Exception("Unable to create WbemLocator");

            dynamic Locator = Activator.CreateInstance(LocatorType)!;

            dynamic Service = Locator.ConnectServer(".", "root\\cimv2");

            dynamic Results = Service.ExecQuery(query);

            List<Dictionary<string, object?>> Output = new();

            foreach (dynamic Item in Results)
            {
                Dictionary<string, object?> Row = new();

                foreach (var Field in Fields)
                {
                    try
                    {
                        dynamic WbemProperty = Item.Properties_.Item(Field.QueryName);

                        if (WbemProperty == null)
                        {
                            Row[Field.Name] = null;
                            continue;
                        }

                        object? Value = WbemProperty.Value;

                        if (Value == null || Value == DBNull.Value)
                        {
                            Row[Field.Name] = null;
                            continue;
                        }

                        Row[Field.Name] = Field.Type switch
                        {
                            ObjectType.String => Translate(Value, typeof(string)),

                            ObjectType.Integer => Translate(Value, typeof(int)),

                            ObjectType.Datetime => Translate(Value, typeof(DateTime)),

                            ObjectType.Array => Translate(Value, typeof(string[])),

                            ObjectType.Ulong => Translate(Value, typeof(ulong)),
                            
                            ObjectType.Uint => Translate(Value, typeof(uint)),

                            ObjectType.Ushort => Translate(Value, typeof(ushort)),

                            ObjectType.Bool => Translate(Value, typeof(bool)),

                            _ => Value
                        };
                    }
                    catch
                    {
                        Row[Field.Name] = null;
                    }
                }

                Output.Add(Row);
            }

            return Output;
        }
    }
}
