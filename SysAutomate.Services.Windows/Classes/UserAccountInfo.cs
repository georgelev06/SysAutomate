using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class UserAccountInfo
    {
        public string Name { get; set; }

        public string Domain { get; set; }

        public string SID { get; set; }

        public bool Disabled { get; set; }

        public bool LocalAccount { get; set; }

        public bool Lockout { get; set; }
    }
}
