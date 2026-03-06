using ComputerSystem.Components;
using ComputerSystem.Devices;
using ComputerSystem.Power;

namespace ComputerSystem.Builders
{
    public class SmartphoneBuilder : DeviceBuilder<Smartphone, SmartphoneBuilder>
    {
        private bool hasCellular = true;
        private bool hasSIMCard = true;

        public SmartphoneBuilder AsFlagshipPhone()
        {
       
            batteryType = BatteryType.Small_2000_3000;
            AddComponent(new Processor("Snapdragon 8 Gen 2", "Qualcomm", 8, 3.36, "ARM"));
            AddComponent(new Memory("LPDDR5X 12GB", "Samsung", MemoryType.RAM, 12, 8533));
            AddComponent(new Memory("UFS 4.0 512GB", "Samsung", MemoryType.Flash, 512, 4200));
            AddComponent(new TouchScreen("Dynamic AMOLED 2X", "Samsung", 6.8, "3088x1440", true, 10));
            AddSoftware("Android 14");
            AddSoftware("Samsung Messages");
            AddSoftware("Samsung Camera");
            AddSoftware("Spotify");
            AddSoftware("Instagram");
            WithNetworkConnection();
            ConnectExternalDevice("Wireless Earbuds");

            return this;
        }

        public SmartphoneBuilder AsMidRangePhone()
        {
    
            batteryType = BatteryType.Small_2000_3000;
            AddComponent(new Processor("Snapdragon 7 Gen 1", "Qualcomm", 8, 2.5, "ARM"));
            AddComponent(new Memory("LPDDR5 8GB", "Samsung", MemoryType.RAM, 8, 6400));
            AddComponent(new Memory("UFS 3.1 256GB", "Samsung", MemoryType.Flash, 256, 2100));
            AddComponent(new TouchScreen("Super AMOLED", "Samsung", 6.5, "2400x1080", true, 10));
            AddSoftware("Android 13");
            AddSoftware("Google Messages");
            AddSoftware("Google Camera");
            WithNetworkConnection();

            return this;
        }

        public SmartphoneBuilder AsBudgetPhone()
        {
          
            batteryType = BatteryType.Small_2000_3000;
            AddComponent(new Processor("MediaTek Dimensity 700", "MediaTek", 8, 2.2, "ARM"));
            AddComponent(new Memory("LPDDR4X 4GB", "Micron", MemoryType.RAM, 4, 2133));
            AddComponent(new Memory("eMMC 5.1 64GB", "Micron", MemoryType.Flash, 64, 400));
            AddComponent(new TouchScreen("IPS LCD", "BOE", 6.5, "1600x720", true, 5));
            AddSoftware("Android 12 Go Edition");
            WithNetworkConnection();

            return this;
        }

        public SmartphoneBuilder WithoutCellular()
        {
            hasCellular = false;
            return this;
        }

        public override Smartphone Build()
        {
            if (string.IsNullOrEmpty(model)) model = "Default Smartphone";
            if (string.IsNullOrEmpty(manufacturer)) manufacturer = "Generic";

            var smartphone = new Smartphone(model, manufacturer, batteryType);

            ConfigureDevice(smartphone);

            return smartphone;
        }
    }
}
