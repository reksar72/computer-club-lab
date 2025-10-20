using System;
using System.Collections.Generic;

public enum DeviceStatus
{
    Free,
    Busy,
    Maintenance
}

public enum DeviceType
{
    Computer,
    GamingConsole,
    VRHeadset
}

public struct Address
{
    public string Street;
    public string City;
    public string ZipCode;

    public Address(string street, string city, string zipCode)
    {
        Street = street;
        City = city;
        ZipCode = zipCode;
    }

    public override string ToString()
    {
        return $"{City}, {Street}";
    }
}

public class Club
{
    private static int _nextId = 1;
    public int Id { get; }
    public string Name;
    public string Phone;
    public Address Location;
    public int YearOpened;
    public decimal MembershipPrice;
    public double Rating;
    public List<Device> Devices = new List<Device>();

    public Club(string name, string phone, Address address)
    {
        Id = _nextId++;
        Name = name;
        Phone = phone;
        Location = address;
        YearOpened = DateTime.Now.Year;
    }

    public override string ToString()
    {
        return $"{Name} ({Location})";
    }
}

public class Device
{
    private static int _nextId = 1;
    public int Id { get; }
    public string Name;
    public string Specifications;
    public DeviceStatus Status;
    public DeviceType Type;
    public decimal HourlyRate;
    
    private int _memoryGB;
    public int MemoryGB
    {
        get => _memoryGB;
        set => _memoryGB = value >= 0 ? value : 0;
    }
    
    private double _weight;
    public double Weight
    {
        get => _weight;
        set => _weight = value >= 0 ? value : 0;
    }

    public Device(string name, string specs, decimal rate, DeviceType type)
    {
        Id = _nextId++;
        Name = name;
        Specifications = specs;
        HourlyRate = rate;
        Type = type;
        Status = DeviceStatus.Free;
    }

    public decimal CalculateCost(int hours)
    {
        return HourlyRate * hours;
    }

    public bool IsAvailable()
    {
        return Status == DeviceStatus.Free;
    }

    public void BookIt()
    {
        Status = DeviceStatus.Busy;
    }

    public override string ToString()
    {
        return $"{Name} ({Status}) - {HourlyRate} руб/час";
    }
}

public class Computer : Device
{
    public string GPU;
    public string CPU;
    public int RAM;

    public Computer(string name, string specs, decimal rate, string gpu, string cpu, int ram)
        : base(name, specs, rate, DeviceType.Computer)
    {
        GPU = gpu;
        CPU = cpu;
        RAM = ram;
        MemoryGB = ram;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, GPU: {GPU}, CPU: {CPU}, RAM: {RAM}GB";
    }
}

public class GamingConsole : Device
{
    public int ControllersCount;
    public string Model;

    public GamingConsole(string name, string specs, decimal rate, int controllers, string model)
        : base(name, specs, rate, DeviceType.GamingConsole)
    {
        ControllersCount = controllers;
        Model = model;
        Weight = 4.5;
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Модель: {Model}, Геймпады: {ControllersCount}";
    }
}

public class Client
{
    private static int _nextId = 1;
    public int Id { get; }
    public string FullName;
    public string Login;
    public decimal Balance;
    public int Age;
    public double DiscountPercent;
    public DateTime RegistrationDate { get; }

    public Client(string fullName, string login, decimal initialBalance, int age = 18)
    {
        Id = _nextId++;
        FullName = fullName;
        Login = login;
        Balance = initialBalance;
        Age = age;
        RegistrationDate = DateTime.Now;
        DiscountPercent = 0;
    }

    public void AddFunds(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Ошибка: сумма должна быть положительной!");
            return;
        }
        Balance += amount;
        Console.WriteLine($"ПОПОЛНИЛ БАЛАНС НА {amount}. ТЕПЕРЬ У НЕГО: {Balance}");
    }

    public bool TryCharge(decimal amount)
    {
        if (amount > Balance)
        {
            Console.WriteLine($"ОШИБКА: ГДЕ ДЕНЬГИ?! НУЖНО: {amount}, А ЕСТЬ: {Balance}");
            return false;
        }
        Balance -= amount;
        return true;
    }

    public override string ToString()
    {
        return $"{FullName} (ID: {Id}), БАЛАНС: {Balance} РУБ.";
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var clubAddress = new Address("ул. Компутерная, 99", "Москва", "123456");
        var club = new Club("КОМПУТЕРЫ", "+7-999-999-99-99", clubAddress);
        
        club.MembershipPrice = 500;
        club.Rating = 4.7;

        Console.WriteLine($"=== ДОБРО ПОЖАЛОВАТЬ В {club.Name} ===");
        Console.WriteLine($"Адрес: {club.Location}");
        Console.WriteLine($"Телефон: {club.Phone}");
        Console.WriteLine($"Рейтинг: {club.Rating}/5");
        Console.WriteLine(new string('=', 50));

        var devices = new List<Device>
        {
            new Computer("Игровой ПК #1", "Игровой компьютер", 150, "RTX 4090", "i9-13900K", 32),
            new GamingConsole("PlayStation 5", "Игровая консоль", 100, 2, "PS5 Digital"),
            new Computer("Стрим ПК", "Стриминговый ПК", 200, "RTX 4080", "i7-13700K", 64),
            new GamingConsole("Xbox Series X", "Игровая консоль", 120, 1, "Xbox Series X")
        };

        club.Devices = devices;

        var clients = new List<Client>
        {
            new Client("Павел Мимимимикин", "ZADIRA_PRO", 0, 20),
            new Client("Владислав Миронов", "KEBAB_SHAURMA", 500, 22),
            new Client("Егор Сухоруков", "RUKI_228", 300, 19)
        };

        var random = new Random();

        foreach (var client in clients)
        {
            Console.WriteLine($"\n>>> {client.FullName} ПОСЕЩАЕТ НАШ КЛУБ <<<");
            Console.WriteLine($"БАЛАНС: {client.Balance} РУБ.");
            Console.WriteLine($"ЗАРЕГИСТРИРОВАН: {client.RegistrationDate:dd.MM.yyyy}");

            var availableDevices = new List<Device>();
            foreach (var device in devices)
            {
                if (device.IsAvailable())
                {
                    availableDevices.Add(device);
                }
            }

            if (availableDevices.Count == 0)
            {
                Console.WriteLine("ВСЁ ЗАНЯТО, ПРИХОДИТЕ ЗАВТРА :(");
                continue;
            }

            var selectedDevice = availableDevices[random.Next(availableDevices.Count)];
            int hours = random.Next(1, 5);
            decimal cost = selectedDevice.CalculateCost(hours);

            Console.WriteLine($"ВЫБРАЛ: {selectedDevice.Name}");
            Console.WriteLine($"ТИП: {selectedDevice.Type}");
            Console.WriteLine($"ВРЕМЯ: {hours} ЧАСА, СТОИМОСТЬ: {cost} РУБ.");

            if (!client.TryCharge(cost))
            {
                decimal addAmount = cost - client.Balance + 100;
                client.AddFunds(addAmount);
                if (!client.TryCharge(cost))
                {
                    Console.WriteLine("ЧТО-ТО ПОШЛО НЕ ТАК...");
                    continue;
                }
            }

            selectedDevice.BookIt();
            Console.WriteLine($"УСТРОЙСТВО ЗАБРОНИРОВАНО! ОСТАТОК: {client.Balance} РУБ.");

            int eventChance = random.Next(1, 11);
            if (eventChance == 1)
            {
                Console.WriteLine("СЛУЧИЛАСЬ ОШИБКА, ДЕНЬГИ НЕ ВОЗВРАЩАЕМ!");
            }
            else if (eventChance <= 3)
            {
                Console.WriteLine("ВЫ ВЫИГРАЛИ 30 МИНУТ БЕСПЛАТНОЙ ИГРЫ!");
            }
        }

        Console.WriteLine("\n" + new string('=', 50));
        Console.WriteLine("ИТОГИ:");

        Console.WriteLine("\nСТАТУС УСТРОЙСТВ:");
        foreach (var device in devices)
        {
            Console.WriteLine($"- {device}");
        }

        Console.WriteLine("\nБАЛАНСЫ КЛИЕНТОВ:");
        foreach (var client in clients)
        {
            Console.WriteLine($"- {client}");
        }

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
// улучшенная валидация
