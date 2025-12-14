using System;

namespace DeliveryService
{
    public class LuxuryCourierVan : DeliveryTruck
    {
        private bool hasPremiumInterior;

        public LuxuryCourierVan(string name, int capacity, bool premiumInterior) : base(name, capacity)
        {
            hasPremiumInterior = premiumInterior;
        }

        public void ActivateClimateControl()
        {
            Console.WriteLine(hasPremiumInterior ? "Climate control on." : "Standard AC on.");
        }

        public override void StartEngine()
        {
            Console.WriteLine("LuxuryCourierVan engine started smoothly.");
        }

        public override bool RequiresSpecialDocking => true;
    }
}