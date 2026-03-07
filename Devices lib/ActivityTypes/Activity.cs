using ComputerSystem;
using ComputerSystem.Devices;
using System;
using System.Collections.Generic;

namespace Devices_lib.ActivityTypes
{
    public abstract class Activity
    {
     
        public string Name { get; set; }
        public abstract bool IsNetworkRequired { get;}
        public abstract bool IsHardwareIntensive { get; }
        public abstract double PowerConsumptionRate { get;} // Від 0.1 до 1.0
        public List<string> RequiredSoftware { get; set; }
        public List<string> RequiredExternalDevices { get; set; }

        public Activity(string name)
        {
            Name = name;
        }

        public bool CanExecute(ElectronicDevice device)
        {
            
            foreach (var software in RequiredSoftware)
                if (!device.HasSoftware(software))
                    return false;

            foreach (var devices in RequiredExternalDevices)
                if (!device.HasDevice(devices))
                    return false;

            if (IsNetworkRequired && !device.IsConnectedToNetwork)
                return false;

            return true;
        }

       

        public override string ToString()
        {
            return $"{Name} - Network: {IsNetworkRequired}, Intensive: {IsHardwareIntensive}";
        }
    }
}