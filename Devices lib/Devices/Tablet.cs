using ComputerSystem.Components;
using ComputerSystem.Power;
using Devices_lib.ActivityTypes;
using System;
using System.Collections.Generic;

namespace ComputerSystem.Devices
{
    public class Tablet : ElectronicDevice
    {

        public bool HasCellularOption { get; private set; }
        public bool IsConvertible { get; private set; }


        public Tablet(string model, string manufacturer, BatteryType batteryType = BatteryType.Large_5000_7000)
            : base(model, manufacturer, new Battery(batteryType))
        {
            HasCellularOption = false; 
            IsConvertible = false;

            installedSoftware.Add("Tablet OS");
            installedSoftware.Add("Drawing App");
            installedSoftware.Add("Media Player");
            installedSoftware.Add("Web Browser");
            installedSoftware.Add("E-Reader");
        }



        public bool WatchVideo(string videoTitle)
        {
            var activity = new VideoActivity(videoTitle, false);

            if (StartActivity(activity))
            {
                return true;
            }
            return false;
        }

        public bool ReadEBook(string bookTitle)
        {
            var activity = new WorkActivity($"Read {bookTitle}");

            if (StartActivity(activity))
            {
                return true;
            }
            return false;
        }

        public bool BrowseWeb(string website)
        {
            var activity = new WorkActivity($"Browsing {website}");

            if (StartActivity(activity))
            {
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
                   $"Type: Tablet\n" +
                   $"Cellular: {HasCellularOption}\n" +
                   $"Convertible: {IsConvertible}\n" +
                   $"Battery - Normal: {batteryTime:F1}h, Intensive: {intensiveTime:F1}h";
        }

        public void InitializeWithDefaultComponents()
        {
            AddComponent(new Processor("Apple M1", "Apple", 8, 3.2, "ARM"));
            AddComponent(new Memory("Unified Memory", "Apple", MemoryType.RAM, 8, 6400));
            AddComponent(new Memory("NVMe SSD", "Apple", MemoryType.SSD, 256, 3500));
            AddComponent(new TouchScreen("Retina Display", "Apple", 10.9, "2360x1640", true, 10));
        }
    }
}