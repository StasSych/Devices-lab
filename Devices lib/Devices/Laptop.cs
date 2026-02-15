using System;
using System.Collections.Generic;
using ComputerSystem.Components;
using ComputerSystem.Power;

namespace ComputerSystem.Devices
{
    public class Laptop : ElectronicDevice
    {
        public bool HasHDMIPort { get; private set; }
        public bool HasUSBPorts { get; private set; }

        public Laptop(string model, string manufacturer, BatteryType batteryType = BatteryType.Large_5000_7000)
            : base(model, manufacturer, new Battery(batteryType))
        {
            HasHDMIPort = true;
            HasUSBPorts = true;

            installedSoftware.Add("Operating System");
            installedSoftware.Add("Office Suite");
            installedSoftware.Add("Web Browser");
            installedSoftware.Add("Media Player");
        }

        public bool Print(string document)
        {
            if (!HasDevice("Printer"))
            {
                Console.WriteLine("Cannot print: No printer connected.");
                return false;
            }

            var printActivity = new Activity(ActivityType.Print, "Print Document")
            {
                RequiredExternalDevices = new List<string> { "Printer" },
                RequiredSoftware = new List<string> { "Print Drivers" }
            };

            if (StartActivity(printActivity))
            {
                Console.WriteLine($"Printing document: {document}");
                return true;
            }

            return false;
        }
        public bool PlayGame(string gameName, bool isOnline = false)
        {
            var gameActivity = new Activity(ActivityType.Game, $"Play {gameName}")
            {
                IsNetworkRequired = isOnline,
                IsHardwareIntensive = true
            };

            gameActivity.RequiredSoftware.Add("Game Engine");
            gameActivity.RequiredSoftware.Add("Graphics Drivers");

            if (isOnline)
            {
                gameActivity.RequiredSoftware.Add("Game Client");
            }

            return StartActivity(gameActivity);
        }

        public bool WorkOnDocument(string documentName)
        {
            var workActivity = new Activity(ActivityType.Work, $"Work on {documentName}");

            if (StartActivity(workActivity))
            {
                Console.WriteLine($"Working on document: {documentName}");
                return true;
            }

            return false;
        }
        public override string GetDeviceInfo()
        {
            var baseInfo = base.GetDeviceInfo();
            var batteryTime = GetRemainingBatteryTime(false);
            var intensiveTime = GetRemainingBatteryTime(true);

            return $"{baseInfo}\n" +
                   $"Type: Laptop\n" +
                   $"Battery - Normal: {batteryTime:F1}h, Intensive: {intensiveTime:F1}h\n" +
                   $"Ports: HDMI: {HasHDMIPort}, USB: {HasUSBPorts}";
        }
        public void InitializeWithDefaultComponents()
        {
            AddComponent(new Processor("Intel Core i7", "Intel", 8, 3.6, "x64"));
            AddComponent(new Memory("DDR4 RAM", "Samsung", MemoryType.RAM, 16, 3200));
            AddComponent(new Memory("NVMe SSD", "Western Digital", MemoryType.SSD, 512, 3500));
            AddComponent(new TouchScreen("Full HD Display", "LG", 15.6, "1920x1080", false));
        }
    }
}
