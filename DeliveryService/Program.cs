using System;

namespace DeliveryService
{
    class Program
    {
        static void Main(string[] args)
        {
            DeliveryTruck truck1 = new DeliveryTruck("Standard Truck", 100);
            RefrigeratedTruck truck2 = new RefrigeratedTruck("Cool Truck", 150);
            LuxuryCourierVan truck3 = new LuxuryCourierVan("Luxury Van", 80, true);

            truck1.StartEngine();
            truck2.StartEngine();
            truck3.StartEngine();

            Console.WriteLine();

            truck1.LoadCargo(200);
            truck1.UnloadCargo(300);

            Console.WriteLine();

            IDeliverable[] myFleet = { truck1, truck2, truck3 };

            foreach (IDeliverable vehicle in myFleet)
            {
                vehicle.LoadCargo(50);
                Console.WriteLine($"Requires special docking: {vehicle.RequiresSpecialDocking}");
            }

            Console.WriteLine();
            truck3.ActivateClimateControl();
        }
    }
}