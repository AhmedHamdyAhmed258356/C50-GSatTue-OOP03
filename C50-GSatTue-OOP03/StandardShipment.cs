using System;
namespace C50_GSatTue_OOP03
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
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
