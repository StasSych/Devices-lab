using System;
using System.Collections.Generic;
using ComputerSystem.Components;
using ComputerSystem.Devices;
using ComputerSystem.Power;

namespace ComputerSystem.Builders
{
    public abstract class DeviceBuilder<T, TBuilder>
        where T : ElectronicDevice
        where TBuilder : DeviceBuilder<T, TBuilder>
    {
        protected string model;
        protected string manufacturer;
        protected BatteryType batteryType = BatteryType.Large_5000_7000;
        protected List<DeviceComponent> components = new();
        protected List<string> software = new();
        protected List<string> externalDevices = new();
        protected bool connectToNetwork = false;

        public TBuilder WithModel(string model)
        {
            this.model = model;
            return (TBuilder)this;
        }

        public TBuilder WithManufacturer(string manufacturer)
        {
            this.manufacturer = manufacturer;
            return (TBuilder)this;
        }

        public TBuilder WithBattery(BatteryType type)
        {
            this.batteryType = type;
            return (TBuilder)this;
        }

        public TBuilder AddComponent(DeviceComponent component)
        {
            components.Add(component);
            return (TBuilder)this;
        }

        public TBuilder AddSoftware(string softwareName)
        {
            software.Add(softwareName);
            return (TBuilder)this;
        }

        public TBuilder ConnectExternalDevice(string deviceName)
        {
            externalDevices.Add(deviceName);
            return (TBuilder)this;
        }

        public TBuilder WithNetworkConnection()
        {
            connectToNetwork = true;
            return (TBuilder)this;
        }

        public abstract T Build();

        protected void ConfigureDevice(T device)
        {
            
            foreach (var component in components)
            {
                device.AddComponent(component);
            }

            
            foreach (var sw in software)
            {
                device.InstallSoftware(sw);
            }

           
            foreach (var extDevice in externalDevices)
            {
                device.ConnectDevice(extDevice);
            }

            
            if (connectToNetwork)
            {
                device.ConnectToNetwork();
            }

          
            device.TurnOn();
        }

       
    }
}