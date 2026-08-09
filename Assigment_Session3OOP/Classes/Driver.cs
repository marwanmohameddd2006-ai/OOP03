using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_Session3OOP.Classes
{
    internal class Driver
    {
        private string?driverid;
        private string? fullname;
        
        public string? DriverId 
        { get
            {
                return driverid;
            }

            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("value");
                }
                driverid = value;

            }
        }
        public string? FullName
        {
            get { return fullname; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentNullException("value");
                }
                fullname = value;
            }
        }
        public int PhoneNumber { get; set; }

        public Driver(string? driverId, string? fullName, int phoneNumber)
        {
            DriverId = driverId;    
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}
