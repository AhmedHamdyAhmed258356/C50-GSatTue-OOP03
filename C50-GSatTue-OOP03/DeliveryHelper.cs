using System;
namespace C50_GSatTue_OOP03
{
    // Static helper class: it is never instantiated, it only holds helper methods.
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("No shipment to print.");
                return;
            }
            // One call, resolved at runtime by the object's real type (dynamic binding).
            shipment.PrintShipment();
            Console.WriteLine($"{ShipmentName(shipment)} Printed Successfully.");
            Console.WriteLine();
        }
        private static string ShipmentName(Shipment shipment)
        {
            string typeName = shipment.GetType().Name;
            if (typeName.EndsWith("Shipment"))
                typeName = typeName.Substring(0, typeName.Length - "Shipment".Length) + " Shipment";
            return typeName;
        }
    }
}
