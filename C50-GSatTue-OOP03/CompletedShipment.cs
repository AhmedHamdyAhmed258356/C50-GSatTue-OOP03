using System;
namespace C50_GSatTue_OOP03
{
    // Sealed class: CompletedShipment cannot be inherited.
    // Writing "public class LateCompletedShipment : CompletedShipment" is a compile error.
    public sealed class CompletedShipment : Shipment
    {
        private string _completionDate;
        public string CompletionDate
        {
            get { return _completionDate; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _completionDate = value;
            }
        }
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
                                 string completionDate, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CompletionDate = completionDate;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            PrintCommonFields();
            PrintRow("Status", "Completed");
            PrintRow("Completion Date", CompletionDate);
            PrintRow("Estimated Cost", EstimatedCost + " EGP");
            PrintFooter();
        }
    }
}
