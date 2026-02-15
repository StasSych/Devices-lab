using System;
using System.Collections.Generic;
using ComputerSystem.Components;
using ComputerSystem.Power;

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

        public bool MakeCall(string phoneNumber, int durationMinutes = 5)
        {
            if (!HasSIMCard)
            {
                Console.WriteLine("Cannot make call: No SIM card inserted.");
                return false;
            }

            var callActivity = new Activity(ActivityType.Work, $"Call to {phoneNumber}")
            {
                IsNetworkRequired = true,
                PowerConsumptionRate = 0.5
            };

            if (StartActivity(callActivity))
            {
                Console.WriteLine($"Calling {phoneNumber}...");
                Console.WriteLine($"Call duration: {durationMinutes} minutes");
                return true;
            }

            return false;
        }

        public bool SendMessage(string phoneNumber, string message)
        {
            var messageActivity = new Activity(ActivityType.Chat, $"Send message to {phoneNumber}")
            {
                IsNetworkRequired = true,
                PowerConsumptionRate = 0.1
            };

            messageActivity.RequiredSoftware.Add("Messaging App");

            if (StartActivity(messageActivity))
            {
                Console.WriteLine($"Sending message to {phoneNumber}: {message}");
                return true;
            }

            return false;
        }

        public bool TakePhoto(bool useFrontCamera = false)
        {
            string cameraType = useFrontCamera ? "Front" : "Rear";
            var photoActivity = new Activity(ActivityType.Work, $"Take photo with {cameraType} camera");

            photoActivity.RequiredSoftware.Add("Camera App");

            if (StartActivity(photoActivity))
            {
                Console.WriteLine($"Photo taken with {cameraType} camera.");
                return true;
            }

            return false;
        }

        public bool PlayMusic(string songName)
        {
            var musicActivity = new Activity(ActivityType.Music, $"Play: {songName}")
            {
                RequiredExternalDevices = new List<string> { "Speakers/Headphones" }
            };

            musicActivity.RequiredSoftware.Add("Media Player");

            if (StartActivity(musicActivity))
            {
                Console.WriteLine($"Now playing: {songName}");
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
