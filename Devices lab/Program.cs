using ComputerSystem;
using ComputerSystem.Builders;
using ComputerSystem.Components;
using ComputerSystem.Devices;
using ComputerSystem.Power;
using System;
using System.Collections.Generic;
using System.Threading;

namespace ComputerSystemDemo
{
    class Program
    {
        static Laptop laptop;
        static Smartphone smartphone;
        static Tablet tablet;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Симуляція комп'ютерної техніки\n");

            var gamingLaptop = new LaptopBuilder()
                .WithModel("Legion Pro 7")
                .WithManufacturer("Lenovo")
                .AsGamingLaptop()
                .ConnectExternalDevice("Gaming Mouse")
                .ConnectExternalDevice("Gaming Headset")
                .Build();

            laptop = gamingLaptop;

            var smartphone1 = new SmartphoneBuilder()
                .WithModel("iPhone 14 Pro")
                .WithManufacturer("Apple")
                .AsFlagshipPhone()
                .ConnectExternalDevice("AirPods Pro")
                .Build();

            smartphone = smartphone1;

            var tablet1 = new TabletBuilder()
                .WithModel("Surface Pro 8")
                .WithManufacturer("Microsoft")
                .AsProTablet()
                .ConnectExternalDevice("Surface Pen")
                .ConnectExternalDevice("Type Cover Keyboard")
                .Build();

            tablet = tablet1;

            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("Меню\n");
                Console.WriteLine("1. Демонстрація ноутбука");
                Console.WriteLine("2. Демонстрація смартфону");
                Console.WriteLine("3. Демонстрація планшета");
                Console.WriteLine("4. Управління ПЗ та пристроями");
                Console.WriteLine("5. Демонстрація живлення");
                Console.WriteLine("6. Статус всіх пристроїв");
                Console.WriteLine("7. Вихід");
                Console.Write("\nВиберіть опцію: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DemonstrateLaptop(laptop);
                        break;
                    case "2":
                        DemonstrateSmartphone(smartphone);
                        break;
                    case "3":
                        DemonstrateTablet(tablet);
                        break;
                    case "4":
                        DeviceManagementMenu();
                        break;
                    case "5":
                        DemonstratePowerAndErrors();
                        break;
                    case "6":
                        ShowAllDeviceStatus(laptop, smartphone, tablet);
                        break;
                    case "7":
                        exit = true;
                        TurnOffAllDevices(laptop, smartphone, tablet);
                        break;
                    default:
                        Console.WriteLine("Неправильний вибір. Спробуйте ще раз.");
                        Thread.Sleep(1000);
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                    Console.ReadKey();
                }
            }

            Console.WriteLine("\n Симуляція завершена!");
        }

        static void DeviceManagementMenu()
        {
            Console.Clear();
            Console.WriteLine("Управління ПЗ та пристроями\n");

            Console.WriteLine("Виберіть пристрій:");
            Console.WriteLine("1. Ноутбук");
            Console.WriteLine("2. Смартфон");
            Console.WriteLine("3. Планшет");
            Console.WriteLine("4. Повернутися назад");

            Console.Write("\nВиберіть опцію: ");
            string deviceChoice = Console.ReadLine();

            ElectronicDevice selectedDevice = deviceChoice switch
            {
                "1" => laptop,
                "2" => smartphone,
                "3" => tablet,
                _ => null
            };

            if (selectedDevice != null)
            {
                ManageDeviceSoftwareAndDevices(selectedDevice);
            }
        }

        static void ManageDeviceSoftwareAndDevices(ElectronicDevice device)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.WriteLine($"Управління: {device.Manufacturer} {device.Model}\n");

                Console.WriteLine("Поточне ПЗ:");
                var software = device.GetInstalledSoftware();
                if (software.Count == 0)
                    Console.WriteLine("  (немає встановленого ПЗ)");
                else
                {
                    for (int i = 0; i < software.Count; i++)
                        Console.WriteLine($"  {i + 1}. {software[i]}");
                }

                Console.WriteLine("\nПідключені пристрої:");
                var devices = device.GetConnectedDevices();
                if (devices.Count == 0)
                    Console.WriteLine("  (немає підключених пристроїв)");
                else
                {
                    for (int i = 0; i < devices.Count; i++)
                        Console.WriteLine($"  {i + 1}. {devices[i]}");
                }

                Console.WriteLine("\nДії");
                Console.WriteLine("1. Встановити нове ПЗ");
                Console.WriteLine("2. Видалити ПЗ");
                Console.WriteLine("3. Підключити зовнішній пристрій");
                Console.WriteLine("4. Відключити зовнішній пристрій");
                Console.WriteLine("5. Повернутися назад");

                Console.Write("\nВиберіть дію: ");
                string action = Console.ReadLine();

                switch (action)
                {
                    case "1":
                        Console.Write("Введіть назву ПЗ для встановлення: ");
                        string swToAdd = Console.ReadLine();
                        device.InstallSoftware(swToAdd);
                        break;

                    case "2":
                        if (software.Count > 0)
                        {
                            Console.Write("Введіть номер ПЗ для видалення: ");
                            if (int.TryParse(Console.ReadLine(), out int swIndex) && swIndex > 0 && swIndex <= software.Count)
                            {
                                device.RemoveSoftware(software[swIndex - 1]);
                            }
                        }
                        break;

                    case "3":
                        Console.Write("Введіть назву пристрою для підключення: ");
                        string devToAdd = Console.ReadLine();
                        device.ConnectDevice(devToAdd);
                        break;

                    case "4":
                        if (devices.Count > 0)
                        {
                            Console.Write("Введіть номер пристрою для відключення: ");
                            if (int.TryParse(Console.ReadLine(), out int devIndex) && devIndex > 0 && devIndex <= devices.Count)
                            {
                                device.DisconnectDevice(devices[devIndex - 1]);
                            }
                        }
                        break;

                    case "5":
                        back = true;
                        break;
                }

                if (!back)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                    Console.ReadKey();
                }
            }
        }

        

        static void DemonstrateLaptop(Laptop laptop)
        {
            Console.Clear();
            Console.WriteLine("Демонстрація ноутбука\n");

            Console.WriteLine(laptop.GetDeviceInfo());
            Console.WriteLine();

            Console.WriteLine("1. Робота з документами:");
            if (laptop.WorkOnDocument("Звіт.docx"))
            {
                SimulateActivity("Пишемо звіт", 1500);
                laptop.StopActivity();
                Console.WriteLine(" Звіт збережено!");
            }

            Console.WriteLine("\n2. Гра в ігри:");
            if (laptop.PlayGame("Cyberpunk 2077", false))
            {
                SimulateActivity("Граємо в гру", 1500);
                laptop.StopActivity();
                Console.WriteLine(" Гра завершена!");
            }

            Console.WriteLine("\n3. Друк документів:");
            if (laptop.Print("Презентація.pdf"))
            {
                SimulateActivity("Друкуємо", 1000);
                laptop.StopActivity();
                Console.WriteLine(" Друк завершено!");
            }

            Console.WriteLine($"\nЧас роботи: {laptop.GetRemainingBatteryTime(false):F1} год");
        }

        static void DemonstrateSmartphone(Smartphone smartphone)
        {
            Console.Clear();
            Console.WriteLine("Демонстрація смартфону\n");

            Console.WriteLine(smartphone.GetDeviceInfo());
            Console.WriteLine();

            Console.WriteLine("1. Телефонний дзвінок:");
            if (smartphone.MakeCall("+380991234567", 2))
            {
                SimulateActivity("Дзвінок триває", 1500);
                smartphone.StopActivity();
                Console.WriteLine("Дзвінок завершено!");
            }

            Console.WriteLine("\n2. Відправка повідомлення:");
            if (smartphone.SendMessage("+380991234567", "Привіт!"))
            {
                SimulateActivity("Відправляємо", 1000);
                smartphone.StopActivity();
                Console.WriteLine(" Повідомлення відправлено!");
            }

            Console.WriteLine("\n3. Фотографування:");
            if (smartphone.TakePhoto(false))
            {
                SimulateActivity("Робимо фото", 1000);
                smartphone.StopActivity();
                Console.WriteLine(" Фото збережено!");
            }

            Console.WriteLine($"\n Час роботи: {smartphone.GetRemainingBatteryTime(false):F1} год");
        }

        static void DemonstrateTablet(Tablet tablet)
        {
            Console.Clear();
            Console.WriteLine("Демонстрація планшету\n");

            Console.WriteLine(tablet.GetDeviceInfo());
            Console.WriteLine();

   

            Console.WriteLine("\n2. Читання книги:");
            if (tablet.ReadEBook("Майстер і Маргарита"))
            {
                SimulateActivity("Читаємо", 1500);
                tablet.StopActivity();
                Console.WriteLine($"Читання завершено!");
            }

            Console.WriteLine("\n3. Перегляд відео:");
            if (tablet.WatchVideo("Документальний фільм"))
            {
                SimulateActivity("Дивимось", 1500);
                tablet.StopActivity();
                Console.WriteLine($" Перегляд завершено!");
            }

            Console.WriteLine($"\n Час роботи: {tablet.GetRemainingBatteryTime(false):F1} год");
        }

        static void DemonstratePowerAndErrors()
        {
            Console.Clear();
            Console.WriteLine("Демонстрація живлення та помилок\n");

            Console.WriteLine("1. Порівняння батарей:\n");

            var smallBattery = new Battery(BatteryType.Small_2000_3000);
            Console.WriteLine($"Мала батарея (2000-3000 мАг):");
            Console.WriteLine($"  - Звичайне: {smallBattery.CalculateRemainingTime(false):F1} год");
            Console.WriteLine($"  - Інтенсивне: {smallBattery.CalculateRemainingTime(true):F1} год\n");

            var largeBattery = new Battery(BatteryType.Large_5000_7000);
            Console.WriteLine($"Велика батарея (5000-7000 мАг):");
            Console.WriteLine($"  - Звичайне: {largeBattery.CalculateRemainingTime(false):F1} год");
            Console.WriteLine($"  - Інтенсивне: {largeBattery.CalculateRemainingTime(true):F1} год\n");


            Console.WriteLine("2. Демонстрація помилок:\n");

            var testDevice = new Laptop("Test", "Test", BatteryType.Small_2000_3000);
            testDevice.TurnOn();

            Console.WriteLine("Спроба запустити гру без ПЗ:");
            var gameActivity = new Activity(ActivityType.Game, "Test Game");
            gameActivity.RequiredSoftware.Add("Game Engine");
            bool canPlay = testDevice.StartActivity(gameActivity);
            Console.WriteLine($"   Результат: {(canPlay ? "Успіх" : "Помилка - відсутнє ПЗ")}\n");

            Console.WriteLine(" Спроба слухати музику без навушників:");
            var musicActivity = new Activity(ActivityType.Music, "Test Music");
            musicActivity.RequiredExternalDevices.Add("Headphones");
            testDevice.InstallSoftware("Media Player");
            bool canListen = testDevice.StartActivity(musicActivity);
            Console.WriteLine($"   Результат: {(canListen ? "Успіх" : "Помилка - відсутні навушники")}\n");

            Console.WriteLine(" Спроба спілкуватись без мережі:");
            var chatActivity = new Activity(ActivityType.Chat, "Test Chat");
            chatActivity.IsNetworkRequired = true;
            chatActivity.RequiredSoftware.Add("Chat App");
            testDevice.InstallSoftware("Chat App");
            testDevice.DisconnectFromNetwork();
            bool canChat = testDevice.StartActivity(chatActivity);
            Console.WriteLine($"   Результат: {(canChat ? "Успіх" : "Помилка - відсутня мережа")}");
        }

        static void ShowAllDeviceStatus(Laptop laptop, Smartphone smartphone, Tablet tablet)
        {
            Console.Clear();
            Console.WriteLine("Статус всіх пристроїв\n");

            Console.WriteLine("1. Ноутбук:");
            Console.WriteLine($"   {laptop.Manufacturer} {laptop.Model}");
            Console.WriteLine($"   Статус: {laptop.GetStatus()}");
            Console.WriteLine($"   ПЗ: {laptop.GetInstalledSoftware().Count}");
            Console.WriteLine($"   Пристрої: {laptop.GetConnectedDevices().Count}");
            Console.WriteLine($"   Батарея: {laptop.GetRemainingBatteryTime(false):F1} год\n");

            Console.WriteLine("2. Смартфон:");
            Console.WriteLine($"   {smartphone.Manufacturer} {smartphone.Model}");
            Console.WriteLine($"   Статус: {smartphone.GetStatus()}");
            Console.WriteLine($"   ПЗ: {smartphone.GetInstalledSoftware().Count}");
            Console.WriteLine($"   Пристрої: {smartphone.GetConnectedDevices().Count}");
            Console.WriteLine($"   Батарея: {smartphone.GetRemainingBatteryTime(false):F1} год\n");

            Console.WriteLine("3. Планшет:");
            Console.WriteLine($"   {tablet.Manufacturer} {tablet.Model}");
            Console.WriteLine($"   Статус: {tablet.GetStatus()}");
            Console.WriteLine($"   ПЗ: {tablet.GetInstalledSoftware().Count}");
            Console.WriteLine($"   Пристрої: {tablet.GetConnectedDevices().Count}");
            Console.WriteLine($"   Батарея: {tablet.GetRemainingBatteryTime(false):F1} год");
        }

        static void TurnOffAllDevices(Laptop laptop, Smartphone smartphone, Tablet tablet)
        {
            Console.WriteLine("\nВимкнення пристроїв...");
            laptop.TurnOff();
            smartphone.TurnOff();
            tablet.TurnOff();
            Console.WriteLine("Всі пристрої вимкнено");
        }

        static void SimulateActivity(string message, int duration)
        {
            Console.Write(message);
            for (int i = 0; i < 3; i++)
            {
                Console.Write(".");
                Thread.Sleep(duration / 3);
            }
            Console.WriteLine();
        }
    }
}