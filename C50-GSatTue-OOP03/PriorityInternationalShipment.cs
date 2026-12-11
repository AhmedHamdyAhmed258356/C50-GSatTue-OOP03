using System;
namespace C50_GSatTue_OOP03
{
    // Inherits from InternationalShipment and overrides the virtual method.
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
                                             string destinationCountry, decimal customsFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, destination)
        {
        }
        // Sealed override: no class that inherits from PriorityInternationalShipment
        // can override GenerateCustomsReport() again. It is a compile error to try.
        public sealed override string GenerateCustomsReport()
        {
            return $"PRIORITY customs report for {TrackingCode}: destination {DestinationCountry}, customs fee {CustomsFee} EGP, handled first.";
        }
    }
}
