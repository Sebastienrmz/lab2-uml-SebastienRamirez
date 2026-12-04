using System;

namespace Lab3SebastienR;

public class Smartphone
{
    private string _brand;
    private string _model;
    private int _batteryLevel;

    public string Brand
    {
        get => _brand;
        set => _brand = value;
    }

    public string Model
    {
        get => _model;
        set => _model = value;
    }

    public int BatteryLevel
    {
        get => _batteryLevel;
        set
        {
            if (value < 0)
                _batteryLevel = 0;
            else if (value > 100)
                _batteryLevel = 100;
            else
                _batteryLevel = value;
        }
    }

    public Smartphone()
    {
        _brand = "Unknown";
        _model = "Unknown";
        _batteryLevel = 0;
    }

    public Smartphone(string brand, string model, int batteryLevel)
    {
        Brand = brand;
        Model = model;
        BatteryLevel = batteryLevel;
    }

    public void ChargeBattery(int amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Charge amount must be positive.");
            return;
        }

        BatteryLevel += amount;
        Console.WriteLine($"{Brand} {Model} charged. Battery: {BatteryLevel}%");
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Battery Level: {BatteryLevel}%");
    }
}
