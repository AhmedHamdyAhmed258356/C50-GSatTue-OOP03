using System;
namespace C50_GSatTue_OOP03
{
    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;
        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }
        // Constructor chaining: the base Shipment constructor does the initialization.
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
                                     string destinationCountry, decimal customsFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        // International cost = Delivery Fee + (Weight x 5) + Customs Fee
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            PrintCommonFields();
            PrintRow("Destination Country", DestinationCountry);
            PrintRow("Customs Fee", CustomsFee + " EGP");
            PrintRow("Estimated Cost", EstimatedCost + " EGP");
            PrintFooter();
        }
        // Virtual method: PriorityInternationalShipment overrides it and seals its override.
        public virtual string GenerateCustomsReport()
        {
            return $"Customs Report for {TrackingCode}: destination {DestinationCountry}, customs fee {CustomsFee} EGP.";
        }
    }
}
