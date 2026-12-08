using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_01
{
    public abstract class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination;


        public string TrackingCode
        { get { return _trackingCode; } }
        public string Description
        { get
            { 
                return _description;
            }
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
                else
                    _description = "Unknown";
            } }
        public decimal Weight { get
            {
                return _weight;
            }
            set
            {
                if (value > 0)
                    _weight = value;
                else _weight = 1;
            }
        }
        public decimal DeliveryFee { get
            { 
                return _deliveryFee;
            }
            private set;
        }
        public DeliveryAddress Destination { get
            { 
                return _destination;
            }
            set 
            {
                if (!string.IsNullOrWhiteSpace(value.city) && !string.IsNullOrWhiteSpace(value.street) && value.buildingNumber > 0)
                {
                    _destination.city = value.city;
                    _destination.street = value.street;
                    _destination.buildingNumber = value.buildingNumber;
                }
                else
                {
                    _destination.city = "Cairo";
                    _destination.street = "Tahrir St.";
                    _destination.buildingNumber = 15;
                }
            }
        }

        public void SetTrackingCode(string trackingCode)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
                _trackingCode = trackingCode;
            else
                _trackingCode = "Unknown";

        }
        public void SetDeliveryFee(decimal deliveryFee)
        {
            if (deliveryFee > 0)
                _deliveryFee = deliveryFee;
            else
                _deliveryFee = 1;
        }
        public abstract decimal EstimatedCost { get; }
        public void UpdateWeight(decimal weight)
        {
            if (weight > 0)
                _weight = weight;
            else
                _weight = Weight;
        }
        public void UpdateWeight(decimal weight, decimal packingWeight)
        {
            if (weight > 0 && packingWeight > 0)
                _weight = weight + packingWeight;
            else
                _weight = Weight;
        }
        public Shipment()
        {
            this.SetTrackingCode("Unknown");
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            _destination = new DeliveryAddress(15, "Tahrir St.", "Cairo");

            Console.WriteLine("Shipment Added Successfully");

        }
        public Shipment(string trackingCode) : this ()
        {
            this.SetTrackingCode(trackingCode);
        }
        public Shipment (string trackingCode,string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : this (trackingCode)
        {
            this.SetTrackingCode(trackingCode);
            if (!string.IsNullOrWhiteSpace(description))
                _description = description;
            else
                _description = "Unknown";
            if (weight > 0)
                _weight = weight;
            else
                _weight = 1;

            if (deliveryFee > 0)
                _deliveryFee = deliveryFee;
            else
                _deliveryFee = 50;
            if (!string.IsNullOrWhiteSpace(destination.city) && !string.IsNullOrWhiteSpace(destination.street) && destination.buildingNumber > 0)
                _destination = destination;
            else
                _destination = new DeliveryAddress(15, "Tahrir St.", "Cairo" );
        }
        public void UpdateDeliveryFee (decimal newFee)
        {
            if (newFee > 0)
                newFee = _deliveryFee;
        }
        public abstract void PrintShipment();

        }
    }

