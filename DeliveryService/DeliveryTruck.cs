using System;

namespace DeliveryService
{
    public class DeliveryTruck : IDeliverable
    {
        private string truckName;
        private int currentLoadWeight;
        private int maxLoadCapacity;

        public DeliveryTruck(string name, int capacity)
        {
            truckName = name;
            maxLoadCapacity = capacity;
            currentLoadWeight = 0;
        }

        public string TruckName => truckName;

        public int CurrentLoadWeight
        {
            get => currentLoadWeight;
            set
            {
                if (value < 0)
                {
                    currentLoadWeight = 0;
                    Console.WriteLine("Warning: Load weight cannot be negative. Set to 0.");
                }
                else if (value > maxLoadCapacity)
                {
                    currentLoadWeight = maxLoadCapacity;
                    Console.WriteLine("Warning: Load exceeds max capacity. Set to max.");
                }
                else
                {
                    currentLoadWeight = value;
                }
            }
        }

        public virtual void StartEngine()
        {
            Console.WriteLine("DeliveryTruck engine started.");
        }

        public virtual bool RequiresSpecialDocking => false;

        public void LoadCargo(int weight)
        {
            CurrentLoadWeight += weight;
            Console.WriteLine($"Loaded {weight}kg of cargo.");
        }

        public void UnloadCargo(int weight)
        {
            CurrentLoadWeight -= weight;
            Console.WriteLine($"Unloaded {weight}kg of cargo.");
        }
    }
}