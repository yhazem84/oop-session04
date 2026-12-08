using System;
using System.Collections.Generic;
using System.Text;
using OOP_01;
using OOP_04;
namespace OOP_02
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee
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
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public ExpressShipment()
        {

        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
    
        public override void PrintShipment()
        {
            Console.WriteLine($"Express Shipment\n\nTracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight} KG\nDelivery Fee: {DeliveryFee} EGP\nExtra Fee: {ExtraFee} EGP\nEstimated Cost: {EstimatedCost} EGP\n"); 
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is out for delivery";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        void ITrackable.Print()
        {
            Console.WriteLine(this.GetTrackingStatus()); 
        }

        void IInsurable.Print()
        {
            Console.WriteLine($"Express Shipment Insurance : {this.CalculateInsurance()} EGP");
        }

    }
}

