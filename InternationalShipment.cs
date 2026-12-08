using System;
using System.Collections.Generic;
using System.Text;
using OOP_01;
using OOP_04;
namespace OOP_02
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public string DestinationCountry {
            get
            {
                return field;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    field = value;
                else
                    field = "Unknown";
            }
        }
        public decimal CustomsFee
        {
            get
            {
                return field;
            }
            set
            {
                if (value >= 0)
                    field = value;
                else
                    field = 0;
            }
        }

        override public decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public InternationalShipment()
        {

        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"International Shipment\n\nTracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight} KG\nDelivery Fee: {DeliveryFee} EGP\nDestination Country: {DestinationCountry}\nCustoms Fee: {CustomsFee} EGP\nEstimated Cost: {EstimatedCost} EGP\n");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report for Shipment {TrackingCode}:\nDestination Country: {DestinationCountry}\nCustoms Fee: {CustomsFee} EGP\n");
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been delivered";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        void ITrackable.Print()
        {
            Console.WriteLine(this.GetTrackingStatus());
        }

        void IInsurable.Print()
        {
            Console.WriteLine($"International Shipment Insurance : {this.CalculateInsurance()} EGP");
        }
    }
}
