using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentOOP05
{
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null) return string.Empty;
            string type = shipment switch
            {
                StandardShipment => "Standard",
                ExpressShipment => "Express",
                InternationalShipment => "International",
                _ => "General"
            };

            string status = shipment.GetTrackingStatus();
            string cleanStatus = status.Contains("Ready") ? "In Transit" :
                                 status.Contains("Out for Delivery") ? "Out For Delivery" :
                                 status.Contains("Delivered") ? "Delivered" : "In Transit";

            return $"{shipment.TrackingCode} | {type} | {shipment.Weight} KG | {cleanStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null) return false;
            return shipment.GetTrackingStatus().Contains("Delivered", StringComparison.OrdinalIgnoreCase);
        }
    }
}

// Asked Ai and I Did Not Understand Some Of It 