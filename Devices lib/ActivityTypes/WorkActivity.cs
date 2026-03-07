using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices_lib.ActivityTypes
{
    
        public class WorkActivity : Activity
        {
            public override bool IsNetworkRequired => true;
            public override bool IsHardwareIntensive => false;
            public override double PowerConsumptionRate => 0.3;

            public WorkActivity(string name) : base(name)
            {
                RequiredSoftware.Add("Office Suite");
            }
        }
    }

