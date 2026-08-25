using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentOOP05
{
    internal class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] shipments;
        private int count;
        private int MaxCapacity;
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            count = 0;
        }
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];
                return null;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i]?.TrackingCode == trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            if (count < MaxCapacity)
            {
                shipments[count++] = shipment;
                Console.WriteLine("Shipment Added Successfully.");
                return true;
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i]?.TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[--count] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSystemTitle($"Delivery Center: {CenterName}");
            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipmentDetails();
            }
        }

        public void PrintTrackingStatuses()
        {
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            for (int i = 0; i < count; i++)
            {
                if (shipments[i] is ITrackable trackable)
                Console.WriteLine(trackable.GetTrackingStatus());
            }
        }

    }
}
