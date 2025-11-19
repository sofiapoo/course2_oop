namespace transport
{
    public class Car : Transport
    {
        protected string Motor;
        
        public Car()
        {
            Speed = 70;
            Color = "pink";
            Weight = 2000;
            Manufacturer = "Germany";
            MaxSpeed = 200;
            Model = "BMW";
            Motor = "V12 з турбонаддувом";
            Fuel = 12.7;
            MaxFuel = 55;
            Console.WriteLine("Створено дефолтне значення!");
        }
        
        public Car(double speed, string color, double weight, string manufacturer, double maxspeed, string model, string motor, double fuel, double maxfuel) : base(speed, color, weight, manufacturer, maxspeed, model, fuel, maxfuel)
        {
            Motor = motor;
        }
        
        static Car()
        {
            Console.WriteLine("Створено машину!");
        }


        public override string GetVehicleType() => "Car";
        
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Мотор: {Motor}");
        }
        
        public void Pump_Tires()
        {
            Console.WriteLine("Шини накачено!");
        }
        
        ~Car()
        {
            CleanUp(false);
            Console.WriteLine($"[DESTRUCTOR] {Model} finalized.");
        }
    }

    public class PassengerCar : Car
    {
        private PassengerCar(double speed, string color, double weight, string manufacturer, double maxspeed, string model, string motor, double fuel, double maxfuel) : base(speed, color, weight, manufacturer, maxspeed, model, motor, fuel, maxfuel)
        { }
        
        static PassengerCar()
        {
            Console.WriteLine("Створено легкову машину!");
        }
        
        public static PassengerCar CreatePassengerCar(double speed, string color, double weight, string manufacturer, double maxspeed, string model, string motor, double fuel, double maxfuel)
        {
            return new PassengerCar(speed, color, weight, manufacturer, maxspeed, model, motor, fuel, maxfuel);
        }

        
        public override string GetVehicleType() => "Passenger Car";
        
        ~PassengerCar()
        {
            CleanUp(false);
            Console.WriteLine($"[DESTRUCTOR] {Model} finalized.");
        }
    }

    public class Truck : Car
    {
        public Truck(double speed, string color, double weight, string manufacturer, double maxspeed, string model, string motor, double fuel, double maxfuel) : base(speed, color, weight, manufacturer, maxspeed, model, motor, fuel, maxfuel)
        { }
        
        public Truck()
        {
            Speed = 90;
            Color = "grey";
            Weight = 5000;
            Manufacturer = "Germany";
            MaxSpeed = 170;
            Model = "Mercedes-Benz";
            Motor = "OM 400/900";
            Fuel = 70;
            MaxFuel = 120;
            Console.WriteLine("Створено дефолтне значення!");
        }
        
        static Truck()
        {
            Console.WriteLine("Створено грузову машину!");
        }

        
        public override string GetVehicleType() => "Truck";
        
        ~Truck()
        {
            CleanUp(false);
            Console.WriteLine($"[DESTRUCTOR] {Model} finalized.");
        }
    }
}