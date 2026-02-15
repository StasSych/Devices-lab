namespace ComputerSystem.Components
{
    public class TouchScreen : DeviceComponent
    {
        public double SizeInches { get; private set; }
        public string Resolution { get; private set; }
        public bool IsMultiTouch { get; private set; }
        public int TouchPoints { get; private set; }

        public TouchScreen(string name, string manufacturer, double sizeInches, string resolution, bool isMultiTouch, int touchPoints = 10)
            : base(name, manufacturer)
        {
            SizeInches = sizeInches;
            Resolution = resolution;
            IsMultiTouch = isMultiTouch;
            TouchPoints = touchPoints;
        }

        public override string GetSpecs()
        {
            return base.GetSpecs() + $", Size: {SizeInches}\", Resolution: {Resolution}, Multi-touch: {IsMultiTouch}";
        }
    }
}