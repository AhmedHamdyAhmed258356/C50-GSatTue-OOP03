using System;
namespace C50_GSatTue_OOP03
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;
        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : this(trackingCode, description, weight, deliveryFee, 0, destination)
        {
        }
        // Constructor chaining: everything is passed to the base Shipment constructor.
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal extraFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        // Express cost = Delivery Fee + (Weight x 5) + Extra Fee
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            PrintCommonFields();
            PrintRow("Extra Fee", ExtraFee + " EGP");
            PrintRow("Estimated Cost", EstimatedCost + " EGP");
            PrintFooter();
        }
    }
}
