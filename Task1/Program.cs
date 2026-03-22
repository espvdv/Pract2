using System;

class TemperatureSensor
{
    public event Action<double>? TemperatureChanged;

    private double _temperature;

    public void SetTemperature(double temperature)
    {
        _temperature = temperature;
        TemperatureChanged?.Invoke(_temperature);
    }
}

class Display
{
    public void Subscribe(TemperatureSensor sensor)
    {
        sensor.TemperatureChanged += ShowTemperature;
    }

    private void ShowTemperature(double temperature)
    {
        Console.WriteLine($"Display: Current temperature {temperature}°C");
    }
}

class AirConditioner
{
    public void Subscribe(TemperatureSensor sensor)
    {
        sensor.TemperatureChanged += React;
    }

    private void React(double temperature)
    {
        if (temperature < 17)
            Console.WriteLine("AirConditioner: Heating ON");
        else if (temperature > 25)
            Console.WriteLine("AirConditioner: Cooling ON");
        else
            Console.WriteLine("AirConditioner: OFF");
    }
}

class SecuritySystem
{
    public void Subscribe(TemperatureSensor sensor)
    {
        sensor.TemperatureChanged += CheckTemperature;
    }

    private void CheckTemperature(double temperature)
    {
        if (temperature > 40)
            Console.WriteLine("SecuritySystem: Overheating detected!");
        else if (temperature < 5)
            Console.WriteLine("SecuritySystem: Freezing risk detected!");
    }
}

class Program
{
    static void Main()
    {
        var sensor = new TemperatureSensor();
        var display = new Display();
        var airConditioner = new AirConditioner();
        var security = new SecuritySystem();

        display.Subscribe(sensor);
        airConditioner.Subscribe(sensor);
        security.Subscribe(sensor);

        sensor.SetTemperature(15);
        sensor.SetTemperature(22);
        sensor.SetTemperature(30);
        sensor.SetTemperature(45);
        sensor.SetTemperature(2);
    }
}