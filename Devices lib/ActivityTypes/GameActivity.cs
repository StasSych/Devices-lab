using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Devices_lib.ActivityTypes
{
    public class GameActivity : Activity
    {
        private readonly bool _isOnline;

        public override bool IsNetworkRequired => _isOnline;
        public override bool IsHardwareIntensive => true;
        public override double PowerConsumptionRate => 0.9;

        public GameActivity(string name, bool isOnline = false) : base(name)
        {
            _isOnline = isOnline;
            RequiredSoftware.Add("Game Engine");
            RequiredSoftware.Add("Graphics Drivers");

            if (isOnline)
                RequiredSoftware.Add("Game Client");
        }
    }
}
