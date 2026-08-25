namespace AssignmentOOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 — Theoretical Questions

            // Q1 Object Copying

            // a) What happens when you assign one object variable to another object variable?
            // Only The Reference [ Memory Address Refere In The Heap ] Is Copied To The New Variable. 

            // b) Does assigning one object to another create a new object? Explain.
            // No, It Creates A New Reference OnThe Stack Pointing To The Existing Object Or Instance In The Heap.

            // c) What is the difference between copying an object and copying its reference?
            // Copying An Object : Creates A Distinct Instance In Memory With Duplicated Data.
            // Copying A Reference : Means Duplicating The Same Instance.
            //                     : Or Means Two Variables Share The Same Data In Memory. 

            // Q2: Shallow Copy vs Deep Copy

            // a) What is a Shallow Copy?
            // - It Creates A New Object And Copies All Value Type Fields.
            // - While In Reference Type Fields, Only The References Are Copied.
            // - It Copies Duplicates The Top-Level Object Only. 

            // b) What is a Deep Copy ?
            // - It Creates A New Object And Copies All Nested Objects.
            // - And The Original and The Copy Are Completely Independent.

            // c) What happens to reference-type members when a Shallow Copy is created?
            // Only The References Are Copied.

            // d) What happens to reference-type members when a Deep Copy is created?
            // A New Objects With Their Owns Copies Of All Nested Objects.

            // e) Give one situation where Deep Copy would be safer than Shallow Copy.
            // When Modifying An Object's Nested Reference Property Without Altering The Original Object's Data.

            // Q3 Static Members

            // a) What is a static field, and how is it different from an instance field?
            // - Belongs To The Class , Not Any Instance
            // - Can Be Accessed Using The Class Name ,Without Creating An Object 
            // An Instance Field Is Allocated Per Object Instance

            // b) What is a static method? Can a static method directly access instance members ?
            // Static Method Can Be Called Without Creating An Object.
            // It Cannot Directly Access Instance Member Because It Does Not Execute In The Context Of An Object Instance.  

            // c) What is a static constructor, and when is it executed ?
            // It's Parameterless CTOR That Runs Once Automatically Before Any Static Member Is Used.

            // d) What is a static class? Can you create an object from a static class?
            // A Class That Contains Only Static Members and Cannot Be Instantiated.

            // Q4 Extension Methods

            // a) What is an Extension Method?
            // It's A Method That Let You Add New Methods To Existing Types Without Modifying The Original Type Or Creating A New Derived Type.

            // b) What keyword must be used in the first parameter of an extension method?
            // this KeyWord.

            // c) Where must an extension method be declared?
            // In A Static Class.

            // d) Can an extension method access private members of the class it extends?
            // No, It Can Be Access Only Public and Internal Members.

            // Q5 Partial Classes and Partial Methods

            // a) What is a Partial Class?
            // It's A Class That Allows You To Split The Definition Of A Class Into Multiple Files , All Parts Are Combined By The Compiler Into A Single Class.

            // b) Why would a developer split one class into multiple files?
            // - To Organize Large Classes Across Multiple Files.
            // - To Separate Auto-Generated Code From Custom Code.
            // - To Allow Different Team Members Or Tools To Extend A Class Without Modifying The Original File. 
            // - To Improve Maintainability and Readability.

            // c) What is a Partial Method ?
            // Is A Method Decleration Without AN Implementation In The Class .

            // d) What happens if a declared partial method has no implementation?
            // The Call Of The Method Will Be Removed By The Compiler.







            #endregion

            #region Part 02 — Practical

            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");

            Console.WriteLine("Creating Shipments...");
            DeliveryAddress addr1 = new DeliveryAddress("Cairo", "Main St", 123);
            DeliveryAddress addr2 = new DeliveryAddress("Giza", "Elharam", 456);
            DeliveryAddress addr3 = new DeliveryAddress("Berlin", "Main St", 33);

            StandardShipment std = new StandardShipment("SH001", "Laptop", 3m, 80m, addr1);
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, addr2, 30m);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment intl = new InternationalShipment("SH003", "Television", 8m, 120m, addr3, "Germany", 100m);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentCreated()}");

            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Shipment assignedRef = std;
            Console.WriteLine($"Original Shipment {std.TrackingCode}");
            Console.WriteLine($"Assigned Shipment {assignedRef.TrackingCode}");
            Console.WriteLine($"Same Object: {object.ReferenceEquals(std, assignedRef)}");

            DeliveryUtilities.PrintSystemTitle("Shallow Copy");
            StandardShipment shallowClone = (StandardShipment)std.ShallowCopy();
            Console.WriteLine($"Original Shipment Address: {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowClone.Destination.City}");

            Console.WriteLine("Changing copied shipment address...");
            shallowClone.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {shallowClone.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {object.ReferenceEquals(std.Destination, shallowClone.Destination)}");

            std.Destination.City = "Cairo";

            DeliveryUtilities.PrintSystemTitle("Deep Copy");
            StandardShipment deepClone = (StandardShipment)std.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepClone.Destination.City}");

            Console.WriteLine("Changing copied shipment address...");
            deepClone.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address: {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address  : {deepClone.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object: {object.ReferenceEquals(std.Destination, deepClone.Destination)}");

            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine(std.GetSummary());
            Console.WriteLine(exp.GetSummary());
            Console.WriteLine(intl.GetSummary());
            Console.WriteLine($"SH001 Is Delivered: {std.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered: {intl.IsDelivered()}");

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            std.UpdateTrackingStatus("Out For Delivery");
            std.UpdateTrackingStatus("Delivered");

            DeliveryCenter center = new DeliveryCenter("Giza");
            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(intl);


            // Trying To Make This Assignment With Helping AI and What I Understand , There Is Some Codes I Did Not Understand. 

            #endregion
        }
    }
    }
