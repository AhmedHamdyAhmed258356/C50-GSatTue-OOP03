using System;
namespace C50_GSatTue_OOP03
{
    // Aggregation: a Driver is a separate object that exists on its own.
    // It can be created before the delivery center and it lives on after the center is gone.
    public class Driver
    {
        private string _driverId;
        private string _fullName;
        private string _phoneNumber;
        public string DriverId
        {
            get { return _driverId; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _driverId = value;
            }
        }
        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _fullName = value;
            }
        }
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _phoneNumber = value;
            }
        }
        public Driver(string driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
        public string GetDriverInfo()
        {
            return $"{DriverId} - {FullName} - {PhoneNumber}";
        }
    }
}
