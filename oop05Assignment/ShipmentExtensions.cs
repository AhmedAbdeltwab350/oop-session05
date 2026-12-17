using System;
using System.Collections.Generic;
using System.Text;

namespace oop05Assignment
{
    public static class ShipmentExtensions
    {
        // Extension Method 1
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
            {
                return "Shipment is null";
            }

            return shipment.TrackingCode + " | " +
                   shipment.ShipmentType + " | " +
                   shipment.Weight.ToString("0.##") + " KG | " +
                   shipment.GetTrackingStatus();
        }


        // Extension Method 2
        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null)
            {
                return false;
            }

            return string.Equals(
                shipment.GetTrackingStatus(),
                "Delivered",
                StringComparison.OrdinalIgnoreCase
            );
        }
    }
}

