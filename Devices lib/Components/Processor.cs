namespace ComputerSystem.Components
{
    public class Processor : DeviceComponent
    {
        public int Cores { get; private set; }
        public double ClockSpeed { get; private set; } // вимірюється у GHz

        public Processor(string name, string manufacturer, int cores, double clockSpeed, string architecture)
            : base(name, manufacturer)
        {
            Cores = cores;
            ClockSpeed = clockSpeed;
        }

        public override string GetSpecs()
        {
            return base.GetSpecs() + $", Cores: {Cores}, Clock: {ClockSpeed}GHz";
        }
    }
}