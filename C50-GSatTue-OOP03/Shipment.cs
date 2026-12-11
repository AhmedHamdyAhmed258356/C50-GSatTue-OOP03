using System;
namespace C50_GSatTue_OOP03
{
    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        // Composition: the shipment creates its own address when it is constructed and
        // there is no setter, so the address belongs to the shipment and cannot outlive it.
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
        // Virtual property: each derived class can calculate its own cost.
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
        // Overload 1: updates the shipment weight only.
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }
        // Overload 2: updates the shipment weight after adding the extra packing weight.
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
        // Virtual method: every derived class overrides it.
        public virtual void PrintShipment()
        {
            Console.WriteLine("Shipment");
            Console.WriteLine();
            PrintCommonFields();
            PrintRow("Estimated Cost", EstimatedCost + " EGP");
            PrintFooter();
        }
        // The rows every shipment prints. Derived classes call this and then add their own rows.
        protected void PrintCommonFields()
        {
            PrintRow("Tracking Code", TrackingCode);
            PrintRow("Description", Description);
            PrintRow("Weight", Weight + " KG");
            PrintRow("Delivery Fee", DeliveryFee + " EGP");
        }
        // One shared label width keeps every column lined up in every shipment type.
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
