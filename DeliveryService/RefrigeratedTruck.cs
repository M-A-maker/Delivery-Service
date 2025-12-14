using System;

namespace DeliveryService
{
    public class RefrigeratedTruck : DeliveryTruck
    {
        public RefrigeratedTruck(string name, int capacity) : base(name, capacity) {}

        public override void StartEngine()
        {
            Console.WriteLine("RefrigeratedTruck engine started. Cooling system activated.");
        }
    }
}