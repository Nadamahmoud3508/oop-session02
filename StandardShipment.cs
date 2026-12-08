using Assignment01S01;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment02S02
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(
    string trackingCode,
    string description,
    decimal weight,
    decimal deliveryFee,
    DeliveryAddress destination)
    : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
}
