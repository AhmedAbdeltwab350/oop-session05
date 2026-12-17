using System;
using System.Collections.Generic;
using System.Text;
using static oop05Assignment.DeliveryAddress;

namespace oop05Assignment
{
    public partial class Shipment
    {
        // Static field
        private static int totalShipmentsCreated;

        // Main properties
        public string TrackingCode { get; set; }

        public string ShipmentType { get; set; }

        public decimal Weight { get; set; }

        public DeliveryAddress DeliveryAddress { get; set; }


        // Static Constructor
        static Shipment()
        {
            totalShipmentsCreated = 0;

            Console.WriteLine("Shipment System Initialized");
        }


        // Normal Constructor
        public Shipment(
            string trackingCode,
            string shipmentType,
            decimal weight,
            DeliveryAddress deliveryAddress,
            string trackingStatus)
        {
            TrackingCode = trackingCode;

            ShipmentType = shipmentType;

            Weight = weight;

            DeliveryAddress = deliveryAddress;

            TrackingStatus = trackingStatus;

            IncreaseShipmentCount();
        }


        // Increase the number of Shipment objects
        private static void IncreaseShipmentCount()
        {
            totalShipmentsCreated++;
        }


        // Static Method
        public static int GetTotalShipmentsCreated()
        {
            return totalShipmentsCreated;
        }


        // Estimated Cost
        public decimal EstimatedCost
        {
            get
            {
                return Weight * 10m;
            }
        }


        // Print Shipment Information
        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code : " + TrackingCode);

            Console.WriteLine("Shipment Type : " + ShipmentType);

            Console.WriteLine("Weight : " + Weight + " KG");

            Console.WriteLine("Delivery City : " + DeliveryAddress.City);

            Console.WriteLine("Estimated Cost : " + EstimatedCost);

            Console.WriteLine("Tracking Status : " + GetTrackingStatus());
        }


        // 1. Object Copying
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }


        // 2. Shallow Copy
        public Shipment ShallowCopy()
        {
            // Creates a new Shipment object
            // but reference-type members are shared.

            Shipment copiedShipment =
                (Shipment)this.MemberwiseClone();

            // Count the newly created object
            IncreaseShipmentCount();

            return copiedShipment;
        }


        // 3. Deep Copy
        public Shipment DeepCopy()
        {
            // Create a new Shipment object
            Shipment copiedShipment =
                (Shipment)this.MemberwiseClone();

            // Create a NEW DeliveryAddress object
            if (DeliveryAddress != null)
            {
                copiedShipment.DeliveryAddress =
                    new DeliveryAddress(DeliveryAddress.City);
            }

            // Count the newly created object
            IncreaseShipmentCount();

            return copiedShipment;
        }
    }
}

