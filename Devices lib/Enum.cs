namespace ComputerSystem
{
    public enum ActivityType
    {
        Work,
        Game,
        Chat,
        Music,
        Video,
        Print
    }

    public enum BatteryType
    {
        Small_2000_3000,    // 2000-3000 mAh (невелика батарея)
        Large_5000_7000     // 5000-7000 mAh (велика батарея)
    }

    public enum MemoryType
    {
        RAM,
        ROM,
        SSD,
        HDD,
        Flash
    }
    public enum PowerStatus
    {
        PluggedIn,
        OnBattery,
        LowBattery,
        CriticalBattery,
        Depleted
    }

    public enum DeviceStatus
    {
        Off,
        On,
        Sleeping,
        Error
    }
}