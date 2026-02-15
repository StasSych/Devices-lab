namespace ComputerSystem.Components
{
    public class Memory : DeviceComponent
    {
        public MemoryType Type { get; private set; }
        public int SizeGB { get; private set; }
        public double Speed { get; private set; } //Вимірюється у MHz

        public Memory(string name, string manufacturer, MemoryType type, int sizeGB, double speed)
            : base(name, manufacturer)
        {
            Type = type;
            SizeGB = sizeGB;
            Speed = speed;
        }

        public override string GetSpecs()
        {
            return base.GetSpecs() + $", Type: {Type}, Size: {SizeGB}GB, Speed: {Speed}MHz";
        }
    }
}