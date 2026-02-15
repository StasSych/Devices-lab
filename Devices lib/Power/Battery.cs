namespace ComputerSystem.Power
{
    public class Battery : PowerSource
    {
        public BatteryType BatteryType { get; private set; }
        public double Voltage { get; private set; } //Вимірюється у V
        public int MaxCapacity { get; private set; } //Вимірюється у mAh

        public Battery(BatteryType type)
            : base(GetCapacityByType(type))
        {
            BatteryType = type;
            MaxCapacity = GetCapacityByType(type);
            Voltage = GetVoltageByType(type);
        }

        private static int GetCapacityByType(BatteryType type)
        {
            return type switch
            {
                BatteryType.Small_2000_3000 => 2500, 
                BatteryType.Large_5000_7000 => 6000, 
                _ => 3000
            }; // середні значення
        }

        private static double GetVoltageByType(BatteryType type)
        {
            return type switch
            {
                BatteryType.Small_2000_3000 => 3.7,
                BatteryType.Large_5000_7000 => 3.8,
                _ => 3.7
            };
        }

        protected override double GetBaseHours(bool isIntensiveUse)
        {
            return BatteryType switch
            {
                BatteryType.Small_2000_3000 => isIntensiveUse ? 16 : 48,
                BatteryType.Large_5000_7000 => isIntensiveUse ? 4 : 12,
                _ => 24
            };
        }

        public override string GetPowerStatus()
        {
            var baseInfo = base.GetPowerStatus();
            var intensiveHours = CalculateRemainingTime(true);
            var normalHours = CalculateRemainingTime(false);

            return $"{baseInfo}\nType: {BatteryType}, Capacity: {MaxCapacity}mAh\n" +
                   $"Intensive use: {intensiveHours:F1}h, Normal use: {normalHours:F1}h";
        }
    }
}