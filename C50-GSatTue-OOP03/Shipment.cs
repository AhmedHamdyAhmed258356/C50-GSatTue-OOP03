using System;
namespace C50_GSatTue_OOP03
{
    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        public DeliveryAddress Destination { get; }
        public string TrackingCode
        {
            get { return _trackingCode; }
        }
        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }
        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
        {
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
            _description = string.IsNullOrWhiteSpace(description) ? "Unknown" : description;
            _weight = weight > 0 ? weight : 1;
            _deliveryFee = deliveryFee > 0 ? deliveryFee : 50;
            Destination = destination;
        }
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine("Shipment");
            Console.WriteLine();
            PrintCommonFields();
            PrintRow("Estimated Cost", EstimatedCost + " EGP");
            PrintFooter();
        }
        protected void PrintCommonFields()
        {
            PrintRow("Tracking Code", TrackingCode);
            PrintRow("Description", Description);
            PrintRow("Weight", Weight + " KG");
            PrintRow("Delivery Fee", DeliveryFee + " EGP");
        }
        protected const int LabelWidth = 21;
        protected void PrintRow(string label, object value)
        {
            Console.WriteLine($"{label.PadRight(LabelWidth)}: {value}");
        }
        protected void PrintFooter()
        {
            Console.WriteLine();
            Console.WriteLine(new string('-', 35));
            Console.WriteLine();
        }
    }
}
