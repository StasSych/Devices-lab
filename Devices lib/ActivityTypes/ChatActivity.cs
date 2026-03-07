using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices_lib.ActivityTypes
{
    public class ChatActivity : Activity
    {
        public override bool IsNetworkRequired => true;
        public override bool IsHardwareIntensive => false;
        public override double PowerConsumptionRate => 0.2;

        public ChatActivity(string name) : base(name)
        {
            RequiredSoftware.Add("Messaging App");
        }
    }
}
