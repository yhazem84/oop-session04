using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_01
{
    public struct DeliveryAddress
    {
        public string city;
        public string street;
        public int buildingNumber;

        public DeliveryAddress(int buildingNumber, string street, string city)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }

        public override string ToString()
        {
            return $"{buildingNumber} {street}, {city}";
        }
    }
}
