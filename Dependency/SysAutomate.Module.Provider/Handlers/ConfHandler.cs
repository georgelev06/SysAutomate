using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SysAutomate.Module.Provider.Handlers
{

    public abstract class ConfHandlerArgs
    {
        public static ConfHandlerArgs? ImportFromNestedKeyValue(KeyValuePair<string, object>[] Nodes) => new ConfNestedHandler("root", BuildKeyValuePairObjectArgs(Nodes));


        private static ConfHandlerArgs[] BuildKeyValuePairObjectArgs(KeyValuePair<string, object>[] Nodes)
        {
            List<ConfHandlerArgs> ConfObjectHandlers = new();
            foreach (KeyValuePair<string, object> Node in Nodes)
            {
                if (Node.Value == null || Node.Key == null)
                    return null!;

                if (Node.Value is KeyValuePair<string, object>[] Child)
                    ConfObjectHandlers.Add(new ConfNestedHandler(Node.Key, BuildKeyValuePairObjectArgs(Child)));
                if (Node.Value is string ChildItem)
                    ConfObjectHandlers.Add(new ConfItemHandler(Node.Key, ChildItem));
            }
            return ConfObjectHandlers.ToArray();
        }

        public abstract string Key { get; }

        public abstract object Value { get; }

        public class ConfNestedHandler(string Key, ConfHandlerArgs[] Children) : ConfHandlerArgs, IEnumerable<ConfHandlerArgs>
        {
            public static implicit operator ConfNestedHandler?(KeyValuePair<string, object>[] Nodes) => ImportFromNestedKeyValue(Nodes) as ConfNestedHandler;
            public override string Key { get; } = Key;
            public override ConfHandlerArgs[] Value { get; } = Children;

            public ConfHandlerArgs this[int Index] { get => Value is ConfHandlerArgs[]? ((Value as ConfNestedHandler[])?[Index] as ConfHandlerArgs)! : throw new ArgumentOutOfRangeException("ConfItemHandler cannot be casted as a ConfNestedHandler"); }
            public ConfHandlerArgs this[string Key] { get => Value is ConfHandlerArgs[]? ((Value as ConfNestedHandler[])?.Where(Child => Child.Key == Key) as ConfHandlerArgs)! : throw new ArgumentOutOfRangeException("ConfItemHandler cannot be casted as a ConfNestedHandler"); }


            public int Length { get => Value.Length; }

            public IEnumerator<ConfHandlerArgs> GetEnumerator() => Value.ToList<ConfHandlerArgs>().GetEnumerator();
            IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        }
        public class ConfItemHandler(string Key, string Value) : ConfHandlerArgs
        {
            public bool HasValue => Value is not null;
            public override string Key { get; } = Key;
            public override object Value { get; } = Value;
        }
    }


}
