using Assignment01S01;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment01s01
{
    internal class DeliveryCenter
    {
        public string? CenterName { get; set; }

        private Shipment[] shipments;

        private int count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            count = 0;
        }

        public DeliveryCenter()
        {
            shipments = new Shipment[10];
        }

        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < 10)
                {
                    return shipments[index];
                }

                return default;
            }

            set
            {
                if (index >= 0 && index < 10)
                {
                    shipments[index] = value;
                }
            }
        }

        // String Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return null;
            }
        }

        public void AddShipment(Shipment shipment)
        {
            if (count < shipments.Length)
            {
                shipments[count] = shipment;
                count++;
            }
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null;
                    count--;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
                Console.WriteLine("----------------");
            }
        }

    }
}
