using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment01S01
{
    public class Shipment
    {

        private string? trackingCode;
        private string? description;
        private decimal weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        // Read Only Property
        public string? TrackingCode
        {
            get { return trackingCode; }
        }

        // Read Write Property
        public string? Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        // Read Write Property
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        // Public Getter - Private Setter
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        // Calculated Read Only Property
        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (decimal)(Weight * 5);
            }
        }

        // Constructor 1
        public Shipment(string? trackingCode, string? description, decimal weight)
        {


            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            Description = "Unknown";
            Weight = 1m;
            DeliveryFee = 50m;
            Destination = new DeliveryAddress();
        }

        // Constructor 2
        public Shipment(string? trackingCode, string? description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {


            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            this.trackingCode = trackingCode;

            Description = string.IsNullOrWhiteSpace(description)
                ? "Unknown" : description;

            Weight = (decimal)(weight > 0 ? weight : 1);

            DeliveryFee = deliveryFee > 0 ? deliveryFee : 50;

            Destination = destination;
        }

        // Update Delivery Fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        // Print Shipment
        public string PrintShipment()
        {
            return $"Tracking Code: {TrackingCode}\n" +
                   $"Description: {Description}\n" +
                   $"Weight: {Weight} kg\n" +
                   $"Delivery Fee: ${DeliveryFee}\n" +
                   $"Estimated Cost: ${EstimatedCost}\n" +
                   $"Destination: {Destination.GetFullAddress()}";
        }





    }
}
