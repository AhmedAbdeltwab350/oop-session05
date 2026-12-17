using System;
using System.Collections.Generic;
using System.Text;

namespace oop05Assignment
{
    public partial class Shipment
    {
        // Partial Method Implementation
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine(
                "Tracking status changed to: " + newStatus
            );
        }
    }
}
