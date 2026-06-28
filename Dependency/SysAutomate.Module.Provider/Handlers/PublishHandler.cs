using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Module.Provider
{

    public class PublishHandler
    {
        public class PublishQuery(PublishHandler @Base, object Metric)
        {
            private readonly Guid ModuleUID = @Base.ModuleUID;

            internal readonly object MetricData = Metric;

            private readonly DateTime Timestamp = DateTime.Now;
            private readonly Guid PublishUID = Guid.NewGuid();



            public struct QueryStatus(PublishHandler @Base, PublishQuery @Object)
            {
                public int Position
                {
                    get
                    {
                        for (int Position = 0; Position < @Base.PublishQueue.Count(); Position++)
                            if (@Base.PublishQueue.ToArray()[Position].PublishUID == @Object.PublishUID)
                                return Position;
                        return -1;
                    }
                }
                public long Size
                {
                    get
                    {
                        long GetSize(object? ObjectSet, HashSet<object> Visited)
                        {
                            if (ObjectSet == null)
                                return 0;

                            Type ObjectType = ObjectSet.GetType();
                            if (ObjectType.IsPrimitive)
                                return PrimitiveSize(ObjectType);

                            if (ObjectType.IsEnum)
                                return PrimitiveSize(Enum.GetUnderlyingType(ObjectType));

                            switch (ObjectSet)
                            {
                                case decimal: return 16;

                                case Guid: return 16;

                                case DateTime: return 8;

                                case TimeSpan: return 8;

                                case DateTimeOffset: return 16;

                                case string ObjectString: return Encoding.UTF8.GetByteCount(ObjectString);
                            }

                            if (!ObjectType.IsValueType)
                                if (!Visited.Add(ObjectSet))
                                    return 0;

                            if (ObjectSet is Array Array)
                            {
                                long Total = 0;

                                foreach (object? Item in Array)
                                    Total += GetSize(Item, Visited);

                                return Total;
                            }

                            if (ObjectSet is IEnumerable Enumerable && ObjectSet is not string)
                            {
                                long Total = 0;

                                foreach (object? Item in Enumerable)
                                    Total += GetSize(Item, Visited);

                                return Total;
                            }

                            long Size = 0;

                            foreach (FieldInfo Field in ObjectType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                                Size += GetSize(Field.GetValue(ObjectSet), Visited);


                            return Size;
                        }

                        int PrimitiveSize(Type ObjectType)
                        {
                            if (ObjectType == typeof(bool)) return 1;
                            if (ObjectType == typeof(byte)) return 1;
                            if (ObjectType == typeof(sbyte)) return 1;

                            if (ObjectType == typeof(short)) return 2;
                            if (ObjectType == typeof(ushort)) return 2;
                            if (ObjectType == typeof(char)) return 2;

                            if (ObjectType == typeof(int)) return 4;
                            if (ObjectType == typeof(uint)) return 4;
                            if (ObjectType == typeof(float)) return 4;

                            if (ObjectType == typeof(long)) return 8;
                            if (ObjectType == typeof(ulong)) return 8;
                            if (ObjectType == typeof(double)) return 8;

                            if (ObjectType == typeof(IntPtr)) return IntPtr.Size;
                            if (ObjectType == typeof(UIntPtr)) return UIntPtr.Size;

                            return 0;
                        }
                        return GetSize(@Object, new HashSet<object>(ReferenceEqualityComparer.Instance));
                    }

                }
                public string Type { get => @Object.MetricData.GetType().Name; }
                public string Hash { get => PublishHandler. }
            }

            private sealed class ReferenceEqualityComparer : IEqualityComparer<object>
            {
                public static readonly ReferenceEqualityComparer Instance = new();

                public new bool Equals(object? x, object? y)
                {
                    return ReferenceEquals(x, y);
                }

                public int GetHashCode(object obj)
                {
                    return RuntimeHelpers.GetHashCode(obj);
                }
            }

            //CHATGPT USED FOR HELP REVIEW ABOVE BEFORE RELEASE ^^
        }

        public class HandlerStatus(PublishHandler @Base)
        {
            public int Length => @Base.PublishQueue.Count;
            public Guid Module => @Base.ModuleUID;

            internal PublishQuery.QueryStatus[] Queue
            {
                get
                {

                    foreach (var (Item, Index) in @Base.PublishQueue.Select((Item, Index) => (Item, Index)))
                    {
                        Console.WriteLine(Item.);
                    }
                    return null;
                }
            }


        }

        internal readonly protected HandlerStatus HanderStatus;

        internal protected Queue<PublishQuery> PublishQueue = new Queue<PublishQuery>();

        internal readonly string ShortTitle = string.Empty;
        internal readonly string LongTitle = string.Empty;
        internal readonly string Description = string.Empty;
        internal readonly string Version = string.Empty;
        internal readonly Guid ModuleUID = Guid.Empty;

        public void Add(object Metric)
        {
            PublishQueue.Enqueue(new(this, Metric));
            var x = HanderStatus.Queue;
        }

        public PublishHandler(ProviderBase @Base)
        {
            ShortTitle = @Base.ShortTitle;
            LongTitle = @Base.LongTitle;
            Description = @Base.Description;
            Version = @Base.Version;
            ModuleUID = @Base.GUID;

            HanderStatus = new(this);
        }
    }
}
