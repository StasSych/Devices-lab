using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices_lib.ActivityTypes
{
    public class PrintActivity : Activity
    {
        public override bool IsNetworkRequired => false;
        public override bool IsHardwareIntensive => false;
        public override double PowerConsumptionRate => 0.3;

        public PrintActivity(string name) : base(name)
        {
            RequiredExternalDevices.Add("Printer");
            RequiredSoftware.Add("Print Drivers");
        }
    }
}
