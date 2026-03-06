using ComputerSystem.Components;
using ComputerSystem.Devices;

namespace ComputerSystem.Builders
{
    public class TabletBuilder : DeviceBuilder<Tablet, TabletBuilder>
    {
        private bool hasStylus = true;
        private bool hasCellular = false;

        public TabletBuilder AsProTablet()
        {
   
            batteryType = BatteryType.Large_5000_7000;
            AddComponent(new Processor("Apple M2", "Apple", 8, 3.5, "ARM"));
            AddComponent(new Memory("Unified Memory 16GB", "Apple", MemoryType.RAM, 16, 6400));
            AddComponent(new Memory("SSD 1TB", "Apple", MemoryType.SSD, 1024, 7000));
            AddComponent(new TouchScreen("Liquid Retina XDR", "Apple", 12.9, "2732x2048", true, 10));
            AddSoftware("iPadOS 17");
            AddSoftware("Procreate");
            AddSoftware("Adobe Fresco");
            AddSoftware("Affinity Designer");
            WithNetworkConnection();
            ConnectExternalDevice("Apple Pencil 2");
            ConnectExternalDevice("Magic Keyboard");

            return this;
        }

        public TabletBuilder AsMediaTablet()
        {
        
            batteryType = BatteryType.Large_5000_7000;
            AddComponent(new Processor("MediaTek Kompanio 1300T", "MediaTek", 8, 2.6, "ARM"));
            AddComponent(new Memory("LPDDR4X 6GB", "Samsung", MemoryType.RAM, 6, 2133));
            AddComponent(new Memory("UFS 2.1 128GB", "Samsung", MemoryType.Flash, 128, 1200));
            AddComponent(new TouchScreen("IPS LCD", "LG", 11.0, "2000x1200", true, 10));
            AddSoftware("Android 13");
            AddSoftware("Netflix");
            AddSoftware("Amazon Prime Video");
            AddSoftware("Spotify");
            WithNetworkConnection();

            return this;
        }

        public TabletBuilder AsKidsTablet()
        {
      
            batteryType = BatteryType.Large_5000_7000;
            AddComponent(new Processor("Unisoc Tiger T618", "Unisoc", 8, 2.0, "ARM"));
            AddComponent(new Memory("LPDDR3 3GB", "Samsung", MemoryType.RAM, 3, 1600));
            AddComponent(new Memory("eMMC 32GB", "Samsung", MemoryType.Flash, 32, 300));
            AddComponent(new TouchScreen("IPS LCD", "BOE", 8.0, "1280x800", true, 5));
            AddSoftware("Android 12 Go Edition");
            AddSoftware("Kids Mode");
            AddSoftware("YouTube Kids");
            WithNetworkConnection();

            return this;
        }

        public TabletBuilder WithCellular()
        {
            hasCellular = true;
            return this;
        }

        public override Tablet Build()
        {
            if (string.IsNullOrEmpty(model)) model = "Default Tablet";
            if (string.IsNullOrEmpty(manufacturer)) manufacturer = "Generic";

            var tablet = new Tablet(model, manufacturer, batteryType);

            ConfigureDevice(tablet);

            return tablet;
        }
    }
}