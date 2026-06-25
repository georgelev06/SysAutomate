using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SysAutomate.Services.Windows.Classes
{
    public class VideoControllerInfo
    {
        public string Name { get; set; }

        public string DriverVersion { get; set; }

        public string VideoProcessor { get; set; }

        public string VideoModeDescription { get; set; }

        public string PNPDeviceID { get; set; }
    }
}
