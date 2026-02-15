using System;

namespace ComputerSystem.Power
{
    public abstract class PowerSource
    {
        public int Capacity { get; protected set; } //Вимірюється у mAh
        public double PowerLevel { get; protected set; } // Від 0.0 до 1.0 (0-100%)
        public bool IsPluggedIn { get; protected set; }

        public event EventHandler<double> PowerLevelChanged;
        public event EventHandler<PowerStatus> PowerStatusChanged;

        protected PowerSource(int capacity)
        {
            Capacity = capacity;
            PowerLevel = 1.0;
            IsPluggedIn = false;
        }

        public virtual double CalculateRemainingTime(bool isIntensiveUse)
        {
            double baseHours = IsPluggedIn ? double.PositiveInfinity : GetBaseHours(isIntensiveUse);
            return baseHours * PowerLevel;
        }

        protected abstract double GetBaseHours(bool isIntensiveUse);

        public virtual void ConsumePower(double amount)
        {
            if (IsPluggedIn) return;

            PowerLevel -= amount;
            if (PowerLevel < 0) PowerLevel = 0;

            OnPowerLevelChanged(PowerLevel);
            OnPowerStatusChanged(GetCurrentPowerStatus());
        }

        public virtual void Charge(double amount)
        {
            PowerLevel += amount;
            if (PowerLevel > 1.0) PowerLevel = 1.0;

            OnPowerLevelChanged(PowerLevel);
            OnPowerStatusChanged(GetCurrentPowerStatus());
        }

        public void PlugIn()
        {
            IsPluggedIn = true;
            Console.WriteLine("Device plugged into power source.");
        }

        public void Unplug()
        {
            IsPluggedIn = false;
            Console.WriteLine("Device unplugged from power source.");
        }

        public virtual PowerStatus GetCurrentPowerStatus()
        {
            if (IsPluggedIn) return PowerStatus.PluggedIn;
            if (PowerLevel > 0.3) return PowerStatus.OnBattery;
            if (PowerLevel > 0.1) return PowerStatus.LowBattery;
            if (PowerLevel > 0.01) return PowerStatus.CriticalBattery;
            return PowerStatus.Depleted;
        }

        protected virtual void OnPowerLevelChanged(double newLevel)
        {
            PowerLevelChanged?.Invoke(this, newLevel);
        }

        protected virtual void OnPowerStatusChanged(PowerStatus status)
        {
            PowerStatusChanged?.Invoke(this, status);
        }

        public virtual string GetPowerStatus()
        {
            var status = GetCurrentPowerStatus();
            var hours = CalculateRemainingTime(false);
            return $"Power: {PowerLevel:P0}, Status: {status}, Remaining: {hours:F1} hours";
        }
    }
}

