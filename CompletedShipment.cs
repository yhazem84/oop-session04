using OOP_01;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_03
{
    public sealed class CompletedShipment : Shipment
    {
        override public decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Completed Shipment\n\nTracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight} KG\nDelivery Fee: {DeliveryFee} EGP\nEstimated Cost: {EstimatedCost} EGP\n");
        }
    }
}
