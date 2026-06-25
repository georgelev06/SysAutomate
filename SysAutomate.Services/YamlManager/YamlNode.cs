using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.YamlManager
{
    public class YamlNode
    {
        public string Key { get; set; } = string.Empty;

        public string? Value { get; set; }

        public List<YamlNode> Children { get; } = new();
    }
}
