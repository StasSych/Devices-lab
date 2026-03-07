using Devices_lib.ActivityTypes;
using System.Collections.Generic;
using System.Diagnostics;

namespace ComputerSystem
{
    public interface IPowerConsumable //Для пристроїв, які споживають енергію
    {
        bool StartActivity(Activity activity);
        void StopActivity();
        double GetRemainingBatteryTime(bool isIntensiveUse = false);
        event EventHandler<double> PowerLevelChanged;
    }

    public interface INetworkDependent //Для перевірки наявності мережевого з'єднання
    {
        bool IsNetworkRequired { get; }
        bool CheckNetworkConnection();
    }

    public interface IExternalDeviceDependent //Для перевірки наявності зовнішніх пристроїв
    {
        List<string> RequiredDevices { get; }
        bool CheckExternalDevices();
    }

    public interface IActivityPerformer //Для виконання завдань
    {
        bool CanPerformActivity(Activity activity);
        string PerformActivity(Activity activity);
    }
}