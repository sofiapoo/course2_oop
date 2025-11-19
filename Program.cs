
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace transport
{
    class Program
    {
        static void Main()
        {
            
            Transport testCar = new Transport(80, "red", 1500, "Test", 200, "TestCar", 5, 50);
            
            testCar.LowFuel += delegate(object sender, LowFuelEventArgs e)
            {
                Console.WriteLine($" Увага! Низький рівень палива: {e.CurrentFuel:F1}л (мін: {e.MinFuelLevel:F1}л)");
            };
            
            testCar.LowFuel += (sender, e) => 
            {
                Console.WriteLine($" Low fuel alert! Current: {e.CurrentFuel:F1}L");
            };
            
            Action<object, LowFuelEventArgs> actionHandler = (sender, e) =>
            {
                Console.WriteLine($"Fuel level critical: {e.CurrentFuel:F1}L");
            };

            Func<object, LowFuelEventArgs, bool> funcHandler = (sender, e) =>
            {
                Console.WriteLine($"[Func] Fuel warning...");
                return e.CurrentFuel > 0;  
            };
            
            testCar.LowFuel += new LowFuelEventHandler(actionHandler);
            
            Console.WriteLine("\n Тестування подій ");
            testCar.Refuel(2); 
            
            Console.WriteLine("\n Тестування колекції ");
            
            VehicleCollection collection = new VehicleCollection();
            collection.Add(new Car(60, "blue", 1200, "Toyota", 180, "Corolla", "1.6L", 40, 50));
            collection.Add(new Truck(70, "white", 4000, "Volvo", 120, "FH16", "D16", 200, 300));
            collection.Add(new Motorcycle(90, "black", 200, "Honda", 220, "CBR", 15, 20));
            
            Transport? found = collection["corolla"];
            
            if (found != null)
            {
                Console.WriteLine($"Знайдено транспорт: {found.Model}");
            }

            Transport? notFound = collection["nonexistent"];
            if (notFound == null)
            {
                Console.WriteLine("Транспорт не знайдено!");
            }
            
            foreach (var vehicle in collection)
            {
                Console.WriteLine($"Колекція містить: {vehicle.Model}");
            }
            
            Console.WriteLine("\n Тестування методів-розширень ");
            
            testCar.DisplayVehicleInfo();
            
            testCar.StartEngine();
            testCar.PerformMaintenance();
            Console.WriteLine($"Потребує техобслуговування: {((IMaintainable)testCar).NeedsMaintenance()}");
            
            ((IRaceParticipant)testCar).JoinRace("Grand Prix");

            Console.WriteLine($"Гонкова швидкість: {((IRaceParticipant)testCar).RaceSpeed}");
            
            Console.WriteLine("\n Тестування абстрактного класу ");
            testCar.CommonOperation();
            testCar.Initialize();

            
            Transport transport = new Transport(); 
            Transport netransport = new Transport(120, "black", 2500, "Germany", 250, "BMW", 44, 66);  
            transport.Rides();
            transport.Paint("green");
            transport.Refuel(5);
            transport.ShowInfo();

            netransport.Rides();
            netransport.Paint("blue");
            netransport.Refuel(6);
            netransport.ShowInfo();

            Car car = new Car();
            Car car1 = new Car(45, "white", 1800, "Ukraine", 100, "Zaporozhets", "МеМЗ-968", 20, 30);
            car.Rides();
            car.Paint("green");
            car.Refuel(5);
            car.ShowInfo();
            car.Pump_Tires();

            car1.Rides();
            car1.Paint("green");
            car1.Refuel(5);
            car1.ShowInfo();
            car1.Pump_Tires();


            PassengerCar pscar2 = PassengerCar.CreatePassengerCar(60, "orange", 1600, "Japan", 100, "Toyota", "1GD-FTV", 30, 70);

            pscar2.Rides();
            pscar2.Paint("green");
            pscar2.Refuel(5);
            pscar2.ShowInfo();
            pscar2.Pump_Tires();

            Truck tr = new Truck();
            Truck tr1 = new Truck(50, "brown", 4000, "China", 4000, "Shacman", "Weichai WP12", 70, 100);

            tr.Rides();
            tr.Paint("green");
            tr.Refuel(5);
            tr.ShowInfo();
            tr.Pump_Tires();

            tr1.Rides();
            tr1.Paint("green");
            tr1.Refuel(5);
            tr1.ShowInfo();
            tr1.Pump_Tires();

            Motorcycle mc = new Motorcycle();
            Motorcycle mc2 = new Motorcycle(80, "gold", 700, "USA", 240, "Harley-davidson", 12, 32);

            mc.Rides();
            mc.Paint("green");
            mc.Refuel(5);
            mc.ShowInfo();

            mc2.Rides();
            mc2.Paint("green");
            mc2.Refuel(5);
            mc2.ShowInfo();


            Console.WriteLine($"Total memory before collection: {GC.GetTotalMemory(false)} bytes");

            transport.Dispose();
            netransport.Dispose();
            car.Dispose();
            car1.Dispose();
            pscar2.Dispose();
            tr.Dispose();
            tr1.Dispose();
            mc.Dispose();
            mc2.Dispose();

            GC.SuppressFinalize(transport);

            GC.ReRegisterForFinalize(transport);
            GC.ReRegisterForFinalize(car);
        
            GC.Collect();
            GC.WaitForPendingFinalizers(); 
            Console.WriteLine($"Total memory after collection: {GC.GetTotalMemory(false)} bytes");

            Console.WriteLine($"Generation of 'tr': {GC.GetGeneration(tr)}");
            Console.WriteLine($"Generation of 'mc': {GC.GetGeneration(mc)}");
        }
    }

    public class VehicleCollection : IEnumerable<Transport>, IComparable<VehicleCollection?>
    {
        private List<Transport> vehicles = new List<Transport>();
        
        public Transport? this[string model]
        {
            get
            {
                return vehicles.FirstOrDefault(v => v.Model != null && v.Model.Equals(model, StringComparison.OrdinalIgnoreCase));
            }
        }
        
        public void Add(Transport vehicle)
        {
            vehicles.Add(vehicle);
        }
        
        public void Remove(Transport vehicle)
        {
            vehicles.Remove(vehicle);
        }
        
        public int CompareTo(VehicleCollection? other)
        {
            if (other == null) return 1;
            return vehicles.Count.CompareTo(other.vehicles.Count);
        }
        
        public IEnumerator<Transport> GetEnumerator()
        {
            return vehicles.GetEnumerator();
        }
        
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    public static class TransportExtensions
    {
        public static void DisplayVehicleInfo(this Transport transport)
        {
            Console.WriteLine(transport.Model.ToUpper());
            transport.ShowInfo();
            Console.WriteLine($"Тип транспортного засобу: {transport.GetVehicleType()}");
        }
        
        public static bool NeedsMaintenance(this IMaintainable maintainable, int daysThreshold = 30)
        {
            return (DateTime.Now - maintainable.LastMaintenance).TotalDays > daysThreshold;
        }
    }
}