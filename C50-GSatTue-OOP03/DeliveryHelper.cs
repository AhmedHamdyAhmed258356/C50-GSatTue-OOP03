using System;
namespace C50_GSatTue_OOP03
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("No shipment to print.");
                return;
            }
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
