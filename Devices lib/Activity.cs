using System;
using System.Collections.Generic;

namespace ComputerSystem
{
    public class Activity
    {
        public ActivityType Type { get; set; }
        public string Name { get; set; }
        public bool IsNetworkRequired { get; set; }
        public bool IsHardwareIntensive { get; set; }
        public double PowerConsumptionRate { get; set; } // Від 0.1 до 1.0
        public List<string> RequiredSoftware { get; set; }
        public List<string> RequiredExternalDevices { get; set; }

        public Activity(ActivityType type, string name)
        {
            Type = type;
            Name = name;
            RequiredSoftware = new List<string>();
            RequiredExternalDevices = new List<string>();

            SetActivityProperties();
        }

        private void SetActivityProperties()
        {
            switch (Type)
            {
                case ActivityType.Work:
                    IsNetworkRequired = true;
                    IsHardwareIntensive = false;
                    PowerConsumptionRate = 0.3;
                    RequiredSoftware.Add("Office programs");
                    break;

                case ActivityType.Game:
                    IsNetworkRequired = true;
                    IsHardwareIntensive = true;
                    PowerConsumptionRate = 0.9;
                    RequiredSoftware.Add("Game Engine");
                    RequiredSoftware.Add("Graphics Drivers");
                    RequiredSoftware.Add("Game");
                    RequiredExternalDevices.Add("GPU");
                    break;

                case ActivityType.Chat:
                    IsNetworkRequired = true;
                    IsHardwareIntensive = false;
                    PowerConsumptionRate = 0.2;
                    RequiredSoftware.Add("Messaging App");
                    break;

                case ActivityType.Music:
                    IsNetworkRequired = false;
                    IsHardwareIntensive = false;
                    PowerConsumptionRate = 0.4;
                    RequiredExternalDevices.Add("Speakers/Headphones");
                    RequiredSoftware.Add("Media Player");
                    break;

                case ActivityType.Video:
                    IsNetworkRequired = true;
                    IsHardwareIntensive = true;
                    PowerConsumptionRate = 0.8;
                    RequiredExternalDevices.Add("Speakers/Headphones");
                    RequiredSoftware.Add("Video Player");
                    break;

                case ActivityType.Print:
                    IsNetworkRequired = false;
                    IsHardwareIntensive = false;
                    PowerConsumptionRate = 0.3;
                    RequiredExternalDevices.Add("Printer");
                    RequiredSoftware.Add("Print Drivers");
                    break;
            }
        }

        public override string ToString()
        {
            return $"{Name} ({Type}) - Network: {IsNetworkRequired}, Intensive: {IsHardwareIntensive}";
        }
    }
}