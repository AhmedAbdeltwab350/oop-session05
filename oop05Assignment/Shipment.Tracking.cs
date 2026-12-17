using System;
using System.Collections.Generic;
using System.Text;

namespace oop05Assignment
{
    public partial class Shipment
    {
        // Tracking Status
        public string TrackingStatus { get; private set; }


        // Get Tracking Status
        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }


        // Update Tracking Status
        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                Console.WriteLine("Tracking status cannot be empty.");

                return;
            }

            if (TrackingStatus != newStatus)
            {
                TrackingStatus = newStatus;

                // Call the Partial Method
                OnTrackingStatusChanged(newStatus);
            }
        }


        // Partial Method Declaration
        partial void OnTrackingStatusChanged(string newStatus);
    }
}

