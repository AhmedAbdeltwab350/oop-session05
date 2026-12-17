namespace oop05Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Part 01

            /*
            Q1: Object Copying

            a) What happens when you assign one object variable to another?

            When we assign one object variable to another,
            both variables refer to the same object in memory.

            b) Does assigning one object to another create a new object?

            No. It only copies the reference, not the actual object.

            c) Difference between copying an object and copying its reference?

            Copying a reference means two variables point to
            the same object.

            Copying an object means creating a new object
            with the same data.


            Q2: Shallow Copy vs Deep Copy

            a) What is a Shallow Copy?

            A shallow copy creates a new object and copies
            the values of its fields.

            b) What is a Deep Copy?

            A deep copy creates a new object and also creates
            new copies of its reference-type objects.

            c) What happens to reference-type members in Shallow Copy?

            They still refer to the same objects in memory.

            d) What happens to reference-type members in Deep Copy?

            New independent objects are created for them.

            e) Give one situation where Deep Copy is safer.

            When copying a Shipment that has a DeliveryAddress.

            If we change the copied shipment's address,
            we do not want the original shipment's address
            to change too. Deep Copy prevents this problem.


            Q3: Static Members

            a) What is a static field?

            A static field belongs to the class itself.
            All objects share the same static field.

            An instance field belongs to each individual object.

            b) What is a static method?

            A static method belongs to the class.

            It can directly access static members,
            but it cannot directly access instance members.

            c) What is a static constructor?

            A static constructor initializes static data.

            It executes automatically once before the class
            is first used. We cannot call it manually.

            d) What is a static class?

            A static class contains only static members.

            We cannot create an object from a static class.


            Q4: Extension Methods

            a) What is an Extension Method?

            An extension method adds a new method to an existing
            class without changing its original code.

            b) What keyword must be used in the first parameter?

            The keyword is: this

            c) Where must an extension method be declared?

            Inside a static class.

            d) Can an extension method access private members?

            No. It can access only members available to it,
            such as public members.


            Q5: Partial Classes and Partial Methods

            a) What is a Partial Class?

            A partial class allows us to divide one class
            into multiple files.

            b) Why split one class into multiple files?

            To organize code, make it easier to understand,
            and allow developers to work on different parts.

            c) What is a Partial Method?

            A partial method is a method declared in one part
            of a partial class and implemented in another part.

            d) What happens if a declared partial method
            has no implementation?

            For a traditional private void partial method,
            the compiler removes its declaration and calls
            when there is no implementation.
            */

            #endregion

            #region  Part 02

            // SYSTEM TITLE

            DeliveryUtilities.PrintSystemTitle();

            // Trigger the static constructor automatically
            Shipment.GetTotalShipmentsCreated();


            // CREATING SHIPMENTS

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");


            // Create Standard Shipment
            Shipment standardShipment = new Shipment(
                "SH001",
                "Standard",
                3m,
                new DeliveryAddress("Cairo"),
                "In Transit"
            );

            Console.WriteLine("Standard Shipment Created");


            // Create Express Shipment
            Shipment expressShipment = new Shipment(
                "SH002",
                "Express",
                2m,
                new DeliveryAddress("Alexandria"),
                "Out For Delivery"
            );

            Console.WriteLine("Express Shipment Created");


            // Create International Shipment
            Shipment internationalShipment = new Shipment(
                "SH003",
                "International",
                8m,
                new DeliveryAddress("Giza"),
                "Delivered"
            );

            Console.WriteLine("International Shipment Created");


            Console.WriteLine();

            Console.WriteLine(
                "Total Shipments Created : " +
                Shipment.GetTotalShipmentsCreated()
            );


            // OBJECT COPYING

            DeliveryUtilities.PrintSystemTitle("Object Copying");


            // Reference Assignment
            Shipment shipment2 = standardShipment;

            Console.WriteLine(
                "Original Shipment : " +
                standardShipment.TrackingCode
            );

            Console.WriteLine(
                "Assigned Shipment : " +
                shipment2.TrackingCode
            );


            // Check if they refer to the same object
            Console.WriteLine(
                "Same Object : " +
                object.ReferenceEquals(
                    standardShipment,
                    shipment2
                )
            );


            // Create an actual copy
            Shipment copiedShipment =
                standardShipment.CopyShipment();

            Console.WriteLine();

            Console.WriteLine(
                "Actual Copy Is Same Object : " +
                object.ReferenceEquals(
                    standardShipment,
                    copiedShipment
                )
            );


            // SHALLOW COPY

            DeliveryUtilities.PrintSystemTitle("Shallow Copy");


            // Create Shallow Copy
            Shipment shallowCopy =
                standardShipment.ShallowCopy();


            Console.WriteLine(
                "Original Shipment Address : " +
                standardShipment.DeliveryAddress.City
            );

            Console.WriteLine(
                "Copied Shipment Address : " +
                shallowCopy.DeliveryAddress.City
            );


            Console.WriteLine();

            Console.WriteLine(
                "Changing copied shipment address..."
            );


            // Change the copied shipment address
            shallowCopy.DeliveryAddress.City = "Giza";


            Console.WriteLine();

            Console.WriteLine(
                "Original Shipment Address : " +
                standardShipment.DeliveryAddress.City
            );

            Console.WriteLine(
                "Copied Shipment Address : " +
                shallowCopy.DeliveryAddress.City
            );


            // Check if both share the same address
            Console.WriteLine();

            Console.WriteLine(
                "Same DeliveryAddress Object : " +
                object.ReferenceEquals(
                    standardShipment.DeliveryAddress,
                    shallowCopy.DeliveryAddress
                )
            );


            // DEEP COPY

            DeliveryUtilities.PrintSystemTitle("Deep Copy");


            // Return original address to Cairo
            standardShipment.DeliveryAddress.City = "Cairo";


            // Create Deep Copy
            Shipment deepCopy = standardShipment.DeepCopy();


            Console.WriteLine(
                "Original Shipment Address : " +
                standardShipment.DeliveryAddress.City
            );

            Console.WriteLine(
                "Copied Shipment Address : " +
                deepCopy.DeliveryAddress.City
            );


            Console.WriteLine();

            Console.WriteLine(
                "Changing copied shipment address..."
            );


            // Change copied address
            deepCopy.DeliveryAddress.City = "Giza";


            Console.WriteLine();

            Console.WriteLine(
                "Original Shipment Address : " +
                standardShipment.DeliveryAddress.City
            );

            Console.WriteLine(
                "Copied Shipment Address : " +
                deepCopy.DeliveryAddress.City
            );


            // Check if both address objects are different
            Console.WriteLine();

            Console.WriteLine(
                "Same DeliveryAddress Object : " +
                object.ReferenceEquals(
                    standardShipment.DeliveryAddress,
                    deepCopy.DeliveryAddress
                )
            );


            // EXTENSION METHODS

            DeliveryUtilities.PrintSystemTitle("Extension Methods");


            // GetSummary()
            Console.WriteLine(standardShipment.GetSummary());

            Console.WriteLine(expressShipment.GetSummary());

            Console.WriteLine(internationalShipment.GetSummary());


            Console.WriteLine();


            // IsDelivered()
            Console.WriteLine(
                "SH001 Is Delivered : " +
                standardShipment.IsDelivered()
            );

            Console.WriteLine(
                "SH003 Is Delivered : " +
                internationalShipment.IsDelivered()
            );


            // TRACKING STATUS

            DeliveryUtilities.PrintSystemTitle("Tracking Status");


            // Change the Standard Shipment Status
            standardShipment.UpdateTrackingStatus(
                "Out For Delivery"
            );


            // STATIC UTILITIES

            DeliveryUtilities.PrintSystemTitle("Static Utilities");


            // Use Static Class
            DeliveryUtilities.PrintSystemTitle("Delivery Center");


            // Get total shipments without creating an object
            Console.WriteLine(
                "Total Shipments Created : " +
                Shipment.GetTotalShipmentsCreated()
            );


            // PARTIAL METHOD

            DeliveryUtilities.PrintSystemTitle("Partial Method");


            // Update status again to demonstrate partial method
            standardShipment.UpdateTrackingStatus(
                "Delivered"
            );


            // ASSIGNMENT COMPLETED

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");


            Console.ReadKey();
        }
            #endregion
    }
    }

