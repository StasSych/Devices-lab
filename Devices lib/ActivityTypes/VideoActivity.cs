using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices_lib.ActivityTypes
{
    public class VideoActivity : Activity
    {
        public override bool IsNetworkRequired { get; }
        public override bool IsHardwareIntensive => true;
        public override double PowerConsumptionRate => 0.8;

        public VideoActivity(string name, bool isStreaming = false) : base(name)
        {
            IsNetworkRequired = isStreaming;
            RequiredExternalDevices.Add("Speakers/Headphones");
            RequiredSoftware.Add("Video Player");
        }
    }
}
