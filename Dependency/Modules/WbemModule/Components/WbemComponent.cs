using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WbemModule.Components
{
    public enum ObjectType
    {
        None,
        String,
        Integer,
        Datetime,
        Array,
        Ulong,
        Uint,
        Ushort,
        Bool,
    }
    public class WbemComponent(string? Name, string? Location, string? OverrideWQI)
    {
        public string Name { get; } = Name ?? null!;
        public string Location { get; } = Location ?? null!;
        public string OverrideWQI { get; } = OverrideWQI ?? null!;

        public Dictionary<string, (string Object, ObjectType Type)> QueryPairs = new();

        public string BuildQuery()
        {
            if (QueryPairs.Count > 0)
                if (OverrideWQI != null)
                    return $"SELECT {string.Join(", ", QueryPairs.Select(Objects => Objects.Value.Object))} FROM {Location} WHERE {OverrideWQI}";
                else
                    return $"SELECT {string.Join(", ", QueryPairs.Select(Objects => Objects.Value.Object))} FROM {Location}";
            else
                return string.Empty;
        }

        public (string Name, string QueryName, ObjectType Type)[] ToFields() => QueryPairs.Select(Objects => (Objects.Key, Objects.Value.Object, Objects.Value.Type)).ToArray();


    }
}
