using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices_lib.ActivityTypes
{
    public class MusicActivity : Activity
    {
        public override bool IsNetworkRequired => false;
        public override bool IsHardwareIntensive => false;
        public override double PowerConsumptionRate => 0.4;

        public MusicActivity(string name) : base(name)
        {
            RequiredExternalDevices.Add("Speakers/Headphones");
            RequiredSoftware.Add("Media Player");
        }
    }
}
