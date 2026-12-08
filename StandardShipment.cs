using System;
using System.Collections.Generic;
using System.Text;

    using OOP_01;
    using OOP_04;
namespace OOP_02
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment()
        {

        }
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Standard Shipment\n\nTracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight} KG\nDelivery Fee: {DeliveryFee} EGP\nEstimated Cost: {EstimatedCost} EGP\n");
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        void ITrackable.Print()
        {
            Console.WriteLine(this.GetTrackingStatus()); ;
        }

        void IInsurable.Print()
        {
            Console.WriteLine($"Standard Shipment Insurance : {this.CalculateInsurance()} EGP");
        }

    }
}
