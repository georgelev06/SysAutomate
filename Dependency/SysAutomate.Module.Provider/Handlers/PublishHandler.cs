using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Module.Provider
{

    public class PublishHandler(ProviderBase @Base)
    {
        public class PublishQuery(PublishHandler @Base, object Metric, Guid? Handle = null!)
        {
            private readonly Guid QueueId = @Base.QueueId;

            internal readonly object MetricData = Metric;

            internal readonly DateTime Timestamp = DateTime.Now;
            internal readonly Guid QueryId = Handle ?? Guid.NewGuid();

            private protected QueryStatus? IQueryStatus;
            public QueryStatus Status => IQueryStatus ??= new(@Base, this);

            internal protected Task? QueryTask;
            public CancellationToken CancellationToken => QueryTask?.IsCanceled ?? false ? new CancellationToken(true) : new CancellationToken(false);
            public Task AccumulateQuery(Task Task) => QueryTask = Task;
            public void CancelQuery() => QueryTask = Task.FromCanceled(CancellationToken);
            public void CompleteQuery() => QueryTask = Task.CompletedTask;
            public void FaultQuery(Exception Exception) => QueryTask = Task.FromException(Exception);
            public void StartQuery(Func<Task> QueryFunction) => QueryTask = Task.Run(QueryFunction, CancellationToken);
            public struct QueryStatus(PublishHandler @Base, PublishQuery @Object)
            {
                public bool IsAccumulated => @Object.QueryTask != null;
                public bool IsCompleted => @Object.QueryTask?.IsCompleted ?? false;
                public bool IsFaulted => @Object.QueryTask?.IsFaulted ?? false;
                public bool IsCanceled => @Object.QueryTask?.IsCanceled ?? false;
                public bool IsRunning => @Object.QueryTask?.Status == TaskStatus.Running;
                public Guid QueueId => @Base.QueueId;
                public Guid QueryId => @Object.QueueId;
                public int Position
                {
                    get
                    {
                        for (int Position = 0; Position < @Base.PublishQueue.Count(); Position++)
                            if (@Base.PublishQueue.ToArray()[Position].QueryId == @Object.QueryId)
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
                public int HashCode { get => @Object.GetHashCode(); }
            }

            //CHATGPT USED FOR HELP REVIEW ABOVE BEFORE RELEASE ^^
        }

        public struct HandlerStatus(PublishHandler @Base)
        {
            public static implicit operator HandlerStatus(PublishHandler @Base) => new(@Base);

            public int Length => @Base.PublishQueue.Count;
            public Guid QueueId => @Base.QueueId;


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
        }

        internal protected Queue<PublishQuery> PublishQueue = new Queue<PublishQuery>();

        internal readonly string ShortTitle = @Base.ShortTitle;
        internal readonly string LongTitle = @Base.LongTitle;
        internal readonly string Description = @Base.Description;
        internal readonly string Version = @Base.Version;
        internal readonly Guid QueueId = @Base.GUID;

        private protected HandlerStatus? IHandlerStatus;
        public HandlerStatus Status => IHandlerStatus ??= new(this);

        public PublishQuery Add(object Metric)
        {
            PublishQuery Query = new(this, Metric);
            PublishQueue.Enqueue(Query);
            return Query;
        }
        public PublishQuery? Dequeue() => PublishQueue.Dequeue();
        public IEnumerable<PublishQuery> Peak() => PublishQueue.Where(Query => Query.QueryTask == null).AsEnumerable();
    }
}
