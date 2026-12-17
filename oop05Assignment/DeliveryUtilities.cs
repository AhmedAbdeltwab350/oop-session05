using System;
using System.Collections.Generic;
using System.Text;

namespace oop05Assignment
{
    public static class DeliveryUtilities
    {
        // Print Separator
        public static void PrintSeparator()
        {
            Console.WriteLine(
                "=========================================="
            );
        }


        // Print Main System Title
        public static void PrintSystemTitle()
        {
            PrintSystemTitle("Smart Delivery Management System");
        }


        // Print Any Title
        public static void PrintSystemTitle(string title)
        {
            PrintSeparator();

            Console.WriteLine(title);

            PrintSeparator();
        }
    }
}
