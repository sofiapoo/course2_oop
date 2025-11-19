using System;

namespace transport
{
    public interface IEngine
    {
        void StartEngine();
        void StopEngine();
        bool IsRunning { get; }
    }

    public interface IMaintainable
    {
        void PerformMaintenance();
        DateTime LastMaintenance { get; set; }
    }

    public interface IRaceParticipant
    {
        void JoinRace(string raceName);
        double RaceSpeed { get; }
    }

    public abstract class AbstractVehicle
    {
        public abstract string GetVehicleType();
        public abstract void Initialize();
        
        public void CommonOperation()
        {
            Console.WriteLine("Common operation for all vehicles");
        }
    }

    public delegate void LowFuelEventHandler(object sender, LowFuelEventArgs e);
    
    public class LowFuelEventArgs : EventArgs
    {
        public double CurrentFuel { get; }
        public double MinFuelLevel { get; }
        
        public LowFuelEventArgs(double currentFuel, double minFuelLevel)
        {
            CurrentFuel = currentFuel;
            MinFuelLevel = minFuelLevel;
        }
    }

    public class Transport : AbstractVehicle, IDisposable, IEngine, IMaintainable, IRaceParticipant
    {
        private bool disposed = false;
        private bool _isEngineRunning = false;
        private DateTime _lastMaintenance = DateTime.MinValue;
        
        public event LowFuelEventHandler? LowFuel;
        
        protected virtual void OnLowFuel(double currentFuel, double minFuelLevel)
        {
            LowFuel?.Invoke(this, new LowFuelEventArgs(currentFuel, minFuelLevel));
        }

        protected double _speed;
        protected double Speed
        {
            get => _speed; 
            set
            {
                if (value >= MaxSpeed)
                {
                    _speed = MaxSpeed;
                }
                else if (value <= 0)
                {
                    _speed = 0;
                }
                else
                {
                    _speed = value;
                }
                
                if (Fuel < MaxFuel * 0.1)
                {
                    OnLowFuel(Fuel, MaxFuel * 0.1);
                }
            }
        }
        
        protected double _fuel;
        protected double Fuel
        {
            get => _fuel;
            set
            {
                _fuel = value;
                if (_fuel < MaxFuel * 0.1)
                {
                    OnLowFuel(_fuel, MaxFuel * 0.1);
                }
            }
        }
        
        protected double MaxFuel;
        protected string Color;
        protected double Weight;
        protected string Manufacturer;
        protected double MaxSpeed;
        public string Model;

        public override string GetVehicleType() => "Base Transport";
        public override void Initialize() => Console.WriteLine($"Initializing {Model}");

        public Transport(double speed, string color, double weight, string manufacturer, double maxspeed, string model, double fuel, double maxfuel) 
        {
            MaxSpeed = maxspeed;
            Speed = speed;
            Color = color;
            Weight = weight;
            Manufacturer = manufacturer;
            Model = model;
            Fuel = fuel;
            MaxFuel = maxfuel;
        }
        
        public Transport() 
        {
            MaxSpeed = 180;
            Speed = 40;
            Color = "red";
            Weight = 1600;
            Manufacturer = "USA";
            Model = "track";
            Fuel = 23.4;
            MaxFuel = 60;
            Console.WriteLine("Створено дефолтне значення!");
        }
        
        static Transport()
        {
            Console.WriteLine("Створено транспорт!");
        }

        
        public void StartEngine()
        {
            _isEngineRunning = true;
            Console.WriteLine($"{Model}: Engine started");
        }

        public void StopEngine()
        {
            _isEngineRunning = false;
            Console.WriteLine($"{Model}: Engine stopped");
        }

        public bool IsRunning => _isEngineRunning;

        public void PerformMaintenance()
        {
            _lastMaintenance = DateTime.Now;
            Console.WriteLine($"{Model}: Maintenance performed");
        }

        public DateTime LastMaintenance
        {
            get => _lastMaintenance;
            set => _lastMaintenance = value;
        }

        
        void IRaceParticipant.JoinRace(string raceName)
        {
            Console.WriteLine($"{Model} joined race: {raceName}");
        }

        double IRaceParticipant.RaceSpeed => _speed * 1.1;

        
        public void Rides()
        {
            if (Speed > 0)
            {
                Console.WriteLine($"Машина їде зі швидкістю {Speed}");
            }
            else
            {
                Console.WriteLine("Машина стоїть.");
            }
        }
        
        public void Paint(string color)
        {
            Color = color;
            Console.WriteLine($"Машину перефарбовано у {color}");
        }
        
        public void Refuel(double refuel)
        {
            if (Fuel + refuel >= MaxFuel)
            {
                Fuel = MaxFuel;
                Console.WriteLine("Машину заправлено до повного");
            }
            else if (refuel < 0)
            {
                Console.WriteLine("Відʼємно машину не заправляють)");
            }
            else
            {
                Fuel += refuel;
                Console.WriteLine("Машину заправлено");
            }
        }
        
        public virtual void ShowInfo()
        {
            Console.WriteLine($"Швидкість: {Speed}, Колір: {Color}, Вага: {Weight}, Виробник: {Manufacturer}, Максимальна швидкість: {MaxSpeed}, Модель: {Model}, Кількість в баку: {Fuel}, Максимальна кількість в баку:{MaxFuel}");
        }

        ~Transport()
        {
            CleanUp(false);
            Console.WriteLine($"[DESTRUCTOR] {Model} finalized.");
        }

        public void Dispose()
        {
            CleanUp(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void CleanUp(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    Console.WriteLine($"[DISPOSE] {Model}: disposing managed resources.");
                }
                Console.WriteLine($"[DISPOSE] {Model}: disposing unmanaged resources.");
                disposed = true;
            }
        }
    }
}