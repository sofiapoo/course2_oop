namespace transport
{
    public class Motorcycle : Transport
    {
        public Motorcycle()
        {
            Speed = 80;
            Color = "purple";
            Weight = 500;
            Manufacturer = "Japan";
            MaxSpeed = 220;
            Model = "Yamaha";
            Fuel = 8;
            MaxFuel = 30;
            Console.WriteLine("Створено дефолтне значення!");
        }
        
        public Motorcycle(double speed, string color, double weight, string manufacturer, double maxspeed, string model, double fuel, double maxfuel) : base(speed, color, weight, manufacturer, maxspeed, model, fuel, maxfuel)
        { }
        
        static Motorcycle()
        {
            Console.WriteLine("Створено мотоцикл!");
        }

        
        public override string GetVehicleType() => "Motorcycle";
        
        ~Motorcycle()
        {
            CleanUp(false);
            Console.WriteLine($"[DESTRUCTOR] {Model} finalized.");
        }
    }
}