using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace SysAutomate.Services.YamlManager
{
    public static class YamlParser
    {
        private static List<YamlNode> YamlNodes { get; set; } = null!;
        private static string YamlInput { get; set; } = null!;
        public static string Location 
        {
            get 
            { 
                return YamlInput; 
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && File.Exists(value))
                    YamlInput = value;
                else
                    throw new FileNotFoundException($"The specified YAML file '{value}' does not exist.");

                RefreshYamlNodes();
            }
        }
        private static void RefreshYamlNodes() => YamlNodes = Parse(File.ReadAllText(YamlInput));

        public static KeyValuePair<string,object>[] Query(string Item)
        {
            List<KeyValuePair<string, object>> QueryResults = new();
            if (YamlNodes is null)
                throw new InvalidCastException("YAML have not been initialized. Please set the Location property to a valid YAML file path.");
            if (string.IsNullOrWhiteSpace(Item))
                throw new ArgumentException("Input query cannot be null or whitespace.", nameof(Item));

            void PopulateChildren(ref Dictionary<string, object> Target, YamlNode Node)
            {
                foreach (YamlNode Child in Node.Children)
                {
                    if (Child == null)
                        return;
                    if (Child.Value != null)
                        Target[Child.Key] = Child.Value;
                    if (Child.Children.Count() > 0)
                    {
                        Dictionary<string, object> Result = new Dictionary<string, object>();
                        PopulateChildren(ref Result, Child);
                        Target[Child.Key] = Result.ToArray();
                    }
                }
                ;
            }

            YamlNodes.Where(x => x.Key.Equals(Item, StringComparison.OrdinalIgnoreCase)).ToList().ForEach(RootComponent =>
            {
                RootComponent.Children.ForEach(SubComponents =>
                {
                    Dictionary<string, object> Result = new Dictionary<string, object>();

                    PopulateChildren(ref Result, SubComponents);

                    QueryResults.Add(new KeyValuePair<string, object>(SubComponents.Key, Result.ToArray()));
                });
            });
            return QueryResults.ToArray();
        }

        public static string[] Methods()
        {
            List<string> Methods = new();
            if (YamlNodes is null)
                throw new InvalidCastException("YAML have not been initialized. Please set the Location property to a valid YAML file path.");
            return YamlNodes.Where(x => x.Children.Count() > 0).Select(x=>x.Key).ToArray();
        }

        private static List<YamlNode> Parse(string Input)
        {
            List<YamlNode> Root = new List<YamlNode>();

            Stack<(int Indent, YamlNode Node)> Stack = new Stack<(int Indent, YamlNode Node)>();

            foreach (string? RawLine in Input.Split('\n'))
            {
                string? Line = RawLine.TrimEnd('\r');

                if (string.IsNullOrWhiteSpace(Line))
                    continue;

                int IndentIndex = Line.TakeWhile(c => c == ' ').Count();

                string YAMLContext = Line.Trim();

                string? Key = null;
                string? Value = null;

                int ColonIndex = YAMLContext.IndexOf(':');

                if (ColonIndex < 0)
                    throw new Exception($"Invalid YAML line: {YAMLContext}");

                Key = YAMLContext[..ColonIndex].Trim();

                if (ColonIndex < YAMLContext.Length - 1)
                {
                    Value = YAMLContext[(ColonIndex + 1)..].Trim();

                    if (Value.Length == 0)
                        Value = null;
                }

                YamlNode Node = new YamlNode()
                {
                    Key = Key,
                    Value = Value
                };

                while (Stack.Count > 0 && Stack.Peek().Indent >= IndentIndex)
                    Stack.Pop();

                if (Stack.Count == 0)
                    Root.Add(Node);
                else
                    Stack.Peek().Node.Children.Add(Node);

                Stack.Push((IndentIndex, Node));
            }

            return Root;
        }
    }
}
