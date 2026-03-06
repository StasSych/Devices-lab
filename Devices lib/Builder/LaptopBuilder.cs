using ComputerSystem.Components;
using ComputerSystem.Devices;

namespace ComputerSystem.Builders
{
    public class LaptopBuilder : DeviceBuilder<Laptop, LaptopBuilder>
    {
        private bool hasKeyboard = true;
        private bool hasTouchPad = true;
        private bool hasHDMI = true;
        private bool hasUSB = true;

        public LaptopBuilder AsGamingLaptop()
        {
            
            AddComponent(new Processor("Intel Core i9-13900H", "Intel", 14, 5.4, "x64"));
            AddComponent(new Memory("DDR5 32GB", "Kingston", MemoryType.RAM, 32, 5600));
            AddComponent(new Memory("NVMe SSD 2TB", "Samsung", MemoryType.SSD, 2048, 7000));
            AddSoftware("Windows 11 Pro");
            AddSoftware("Steam");
            AddSoftware("NVIDIA GeForce Experience");
            AddSoftware("DirectX 12");
            WithNetworkConnection();

            return this;
        }

        public LaptopBuilder AsOfficeLaptop()
        {
            
            AddComponent(new Processor("Intel Core i5-1335U", "Intel", 10, 4.6, "x64"));
            AddComponent(new Memory("DDR4 16GB", "Samsung", MemoryType.RAM, 16, 3200));
            AddComponent(new Memory("SSD 512GB", "WD", MemoryType.SSD, 512, 3500));
            AddSoftware("Windows 11 Pro");
            AddSoftware("Microsoft Office 365");
            AddSoftware("Adobe Acrobat Reader");
            WithNetworkConnection();
            ConnectExternalDevice("Printer");

            return this;
        }

        public LaptopBuilder AsBudgetLaptop()
        {
            
            AddComponent(new Processor("Intel Core i3-1215U", "Intel", 6, 4.4, "x64"));
            AddComponent(new Memory("DDR4 8GB", "Samsung", MemoryType.RAM, 8, 2666));
            AddComponent(new Memory("SSD 256GB", "Kingston", MemoryType.SSD, 256, 2000));
            AddSoftware("Windows 11 Home");
            AddSoftware("LibreOffice");
            WithNetworkConnection();

            return this;
        }

        public override Laptop Build()
        {
            if (string.IsNullOrEmpty(model)) model = "Default Laptop";
            if (string.IsNullOrEmpty(manufacturer)) manufacturer = "Generic";

            var laptop = new Laptop(model, manufacturer, batteryType);



            ConfigureDevice(laptop);

            if (laptop.GetComponent<TouchScreen>() == null)
            {
                laptop.AddComponent(new TouchScreen("Standard Display", "Generic", 15.6, "1920x1080", false));
            }

            return laptop;
        }
    }
}