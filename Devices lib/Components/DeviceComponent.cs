namespace ComputerSystem.Components
{
    public abstract class DeviceComponent
    {
        public string Name { get; protected set; }
        public string Manufacturer { get; protected set; }
        public bool IsFunctional { get; protected set; }

        protected DeviceComponent(string name, string manufacturer)
        {
            Name = name;
            Manufacturer = manufacturer;
            IsFunctional = true;
        }

        public virtual void Initialize()
        {
            Console.WriteLine($"Initializing {Name} from {Manufacturer}");
        }

        public virtual string GetSpecs()
        {
            return $"{Name} by {Manufacturer}, Functional: {IsFunctional}";
        }

        public void MarkAsFaulty()
        {
            IsFunctional = false;
            Console.WriteLine($"{Name} marked as faulty!");
        }

        
    }
}
