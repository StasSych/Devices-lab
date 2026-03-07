using ComputerSystem.Components;
using ComputerSystem.Power;
using Devices_lib.ActivityTypes;
using System;
using System.Collections.Generic;

namespace ComputerSystem.Devices
{
    public class Smartphone : ElectronicDevice
    {
        public bool HasCellular { get; private set; }
        public bool HasSIMCard { get; private set; }

        public Smartphone(string model, string manufacturer, BatteryType batteryType = BatteryType.Small_2000_3000)
            : base(model, manufacturer, new Battery(batteryType))
        {
            HasCellular = true;
            HasSIMCard = true;

            installedSoftware.Add("Mobile OS");
            installedSoftware.Add("Messaging App");
            installedSoftware.Add("Camera App");
            installedSoftware.Add("Media Player");
            installedSoftware.Add("Web Browser");
        }

        public bool MakeCall(string phoneNumber, int duration)
        {
            // Дзвінок - це специфічна активність, можна створити окремий клас
            // Але для простоти використаємо ChatActivity
            var activity = new ChatActivity($"Call to {phoneNumber}");
            return StartActivity(activity);
        }

        public bool SendMessage(string phoneNumber, string message)
        {
            var activity = new ChatActivity($"Sending message to {phoneNumber}: {message}");
            return StartActivity(activity);
           
        }

        public bool TakePhoto()
        {
            var activity = new WorkActivity("Taking photo");
            return StartActivity(activity);
        }

        public bool PlayMusic(string songName)
        {
            var activity = new MusicActivity(songName);
            return StartActivity(activity);
        }

        public override string GetDeviceInfo()
        {
            var baseInfo = base.GetDeviceInfo();
            var batteryTime = GetRemainingBatteryTime(false);
            var intensiveTime = GetRemainingBatteryTime(true);

            return $"{baseInfo}\n" +
                   $"Type: Smartphone\n" +
                   $"Cellular: {HasCellular}, SIM: {HasSIMCard}\n" +
                   $"Battery - Normal: {batteryTime:F1}h, Intensive: {intensiveTime:F1}h";
        }

        public void InitializeWithDefaultComponents()
        {
            AddComponent(new Processor("Snapdragon 888", "Qualcomm", 8, 2.84, "ARM"));
            AddComponent(new Memory("LPDDR5 RAM", "Samsung", MemoryType.RAM, 8, 6400));
            AddComponent(new Memory("UFS 3.1", "Samsung", MemoryType.Flash, 128, 2100));
            AddComponent(new TouchScreen("AMOLED Display", "Samsung", 6.7, "2400x1080", true, 10));
        }
    }
}
