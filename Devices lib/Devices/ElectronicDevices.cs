using ComputerSystem.Components;
using ComputerSystem.Power;
using Devices_lib.ActivityTypes;
using Devices_lib.ActivityTypes.ComputerSystem.Activities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ComputerSystem.Devices
{
    public abstract class ElectronicDevice : IPowerConsumable
    {

        protected List<DeviceComponent> components = new List<DeviceComponent>();
        public PowerSource powerSource;

        protected List<string> installedSoftware = new List<string>();
        protected bool networkStatus = false;
        protected List<string> connectedDevices = new List<string>();
        protected Activity currentActivity = null;
        protected DeviceStatus status = DeviceStatus.Off;

        public string Model { get; protected set; }
        public string Manufacturer { get; protected set; }

        public event EventHandler<double> PowerLevelChanged;
        public event EventHandler<Activity> ActivityChanged;
        public event EventHandler<DeviceStatus> StatusChanged;

        protected ElectronicDevice(string model, string manufacturer, PowerSource powerSource)
        {
            Model = model;
            Manufacturer = manufacturer;
            this.powerSource = powerSource;

            this.powerSource.PowerLevelChanged += OnPowerSourceLevelChanged;
        }

        public void AddComponent(DeviceComponent component)
        {
            components.Add(component);
            component.Initialize();
            Console.WriteLine($"Added component: {component.Name}");
        }

        public T GetComponent<T>() where T : DeviceComponent
        {
            return components.OfType<T>().FirstOrDefault();
        }

        public IEnumerable<T> GetComponents<T>() where T : DeviceComponent
        {
            return components.OfType<T>();
        }

        public virtual void InstallSoftware(string software)
        {
            if (!installedSoftware.Contains(software))
            {
                installedSoftware.Add(software);
                Console.WriteLine($"Software '{software}' installed successfully.");
            }
            else
            {
                Console.WriteLine($"Software '{software}' is already installed.");
            }
        }

        public virtual void RemoveSoftware(string software)
        {
            if (installedSoftware.Remove(software))
            {
                Console.WriteLine($"Software '{software}' uninstalled successfully.");
            }
            else
            {
                Console.WriteLine($"Software '{software}' is not installed.");
            }
        }

        public List<string> GetInstalledSoftware()
        {
            
            return new List<string>(installedSoftware);
        }

        public bool HasSoftware(string software)
        {
            return installedSoftware.Contains(software);
        }

        public virtual void ConnectToNetwork()
        {
            networkStatus = true;
            Console.WriteLine("Connected to network.");
        }

        public virtual void DisconnectFromNetwork()
        {
            networkStatus = false;
            Console.WriteLine("Disconnected from network.");
        }

        public bool IsConnectedToNetwork => networkStatus;

        public virtual void ConnectDevice(string device)
        {
            if (!connectedDevices.Contains(device))
            {
                connectedDevices.Add(device);
                Console.WriteLine($"Device '{device}' connected.");
            }
        }

        public virtual void DisconnectDevice(string device)
        {
            connectedDevices.Remove(device);
            Console.WriteLine($"Device '{device}' disconnected.");
        }

        public List<string> GetConnectedDevices()
        {
            return new List<string>(connectedDevices);
        }

        public bool HasDevice(string device)
        {
            return connectedDevices.Contains(device);
        }

 
        public virtual bool CanPerformActivity(Activity activity)
        {
            if (powerSource.GetCurrentPowerStatus() == PowerStatus.Depleted)
            {
                Console.WriteLine("Cannot perform activity: Battery depleted.");
                return false;
            }

            foreach (var software in activity.RequiredSoftware)
            {
                if (!HasSoftware(software))
                {
                    Console.WriteLine($"Cannot perform activity: Missing software '{software}'.");
                    return false;
                }
            }

            if (activity.IsNetworkRequired && !IsConnectedToNetwork)
            {
                Console.WriteLine("Cannot perform activity: Network connection required.");
                return false;
            }

            foreach (var device in activity.RequiredExternalDevices)
            {
                if (!HasDevice(device))
                {
                    Console.WriteLine($"Cannot perform activity: Missing device '{device}'.");
                    return false;
                }
            }

            foreach (var component in components)
            {
                if (!component.IsFunctional)
                {
                    Console.WriteLine($"Cannot perform activity: Component '{component.Name}' is faulty.");
                    return false;
                }
            }

            return true;
        }

        public virtual bool StartActivity(ActivityType type, string name)
        {
            var activity = ActivityFactory.CreateActivity(type, name);
            return StartActivity(activity);
        }

        public virtual void StopActivity()
        {
            if (currentActivity != null)
            {
                Console.WriteLine($"Stopped activity: {currentActivity.Name}");
                currentActivity = null;

                if (status == DeviceStatus.On)
                {
                    status = DeviceStatus.Sleeping;
                    OnStatusChanged(status);
                }
            }
        }

        public double GetRemainingBatteryTime(bool isIntensiveUse = false)
        {
            return powerSource.CalculateRemainingTime(isIntensiveUse);
        }

        public virtual void TurnOn()
        {
            if (status == DeviceStatus.Off && powerSource.GetCurrentPowerStatus() != PowerStatus.Depleted)
            {
                status = DeviceStatus.On;
                OnStatusChanged(status);
                Console.WriteLine($"{Model} turned ON.");
            }
            else if (powerSource.GetCurrentPowerStatus() == PowerStatus.Depleted)
            {
                Console.WriteLine("Cannot turn on: Battery depleted.");
            }
        }

        public virtual void TurnOff()
        {
            StopActivity();
            status = DeviceStatus.Off;
            OnStatusChanged(status);
            Console.WriteLine($"{Model} turned OFF.");
        }

        public DeviceStatus GetStatus() => status;

        protected virtual void OnPowerSourceLevelChanged(object sender, double level)
        {
            PowerLevelChanged?.Invoke(this, level);

            if (level < 0.05 && level > 0)
            {
                Console.WriteLine("Warning: Battery critically low!");
            }
            else if (level == 0)
            {
                Console.WriteLine("Battery depleted. Device will shut down.");
                TurnOff();
            }
        }


        protected virtual void OnActivityChanged(Activity activity)
        {
            ActivityChanged?.Invoke(this, activity);
        }

        protected virtual void OnStatusChanged(DeviceStatus newStatus)
        {
            StatusChanged?.Invoke(this, newStatus);
        }

        public virtual string GetDeviceInfo()
        {
            return $"{Manufacturer} {Model}\n" +
                   $"Status: {status}\n" +
                   $"Components: {components.Count}, Software: {installedSoftware.Count}\n" +
                   $"Network: {networkStatus}, Connected devices: {connectedDevices.Count}";
        }

        public virtual void DisplayComponents()
        {
            Console.WriteLine("\nDevice Components:");
            foreach (var component in components)
            {
                Console.WriteLine($"- {component.GetSpecs()}");
            }
        }

        public virtual bool StartActivity(Activity activity)
        {
            if (!activity.CanExecute(this))
            {
                Console.WriteLine($"Cannot start activity: {activity.Name}");
                return false;
            }

            // Зупиняємо поточну активність
            StopActivity();

            currentActivity = activity;
            status = DeviceStatus.On;

            // Витрачаємо енергію
            if (!powerSource.IsPluggedIn)
            {
                double consumptionRate = activity.IsHardwareIntensive ?
                    activity.PowerConsumptionRate * 1.5 : activity.PowerConsumptionRate;
                powerSource.ConsumePower(consumptionRate * 0.01);
            }

            OnActivityChanged(activity);
            OnStatusChanged(status);

            Console.WriteLine($"Started activity: {activity.Name}");
            return true;
        }


        ~ElectronicDevice()
        {

            powerSource.PowerLevelChanged -= OnPowerSourceLevelChanged;
        }
    }
}