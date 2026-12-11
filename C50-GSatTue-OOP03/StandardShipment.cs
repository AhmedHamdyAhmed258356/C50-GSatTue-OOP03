using System;
namespace C50_GSatTue_OOP03
{
    public class StandardShipment : Shipment
    {
        // Constructor chaining: the base Shipment constructor does the initialization.
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        // EstimatedCost is not overridden: the standard shipment keeps the inherited calculation.
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            PrintCommonFields();
            PrintRow("Estimated Cost", EstimatedCost + " EGP");
            PrintFooter();
        }
    }
}
