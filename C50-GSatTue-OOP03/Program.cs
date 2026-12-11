#region Part 01 - Theoretical Questions
// Q1 (a) Method Overloading vs Method Overriding:
// Overloading means several methods with the same name in the same class, but with a different
// parameter list (number, types or order of parameters). The compiler chooses the right one from
// the arguments you pass. Overriding means a derived class rewrites a method that the base class
// marked virtual (or abstract) with the exact same signature, and the version that runs is chosen
// at runtime from the object's real type.
// Q1 (b) Static Binding vs Dynamic Binding:
// Static binding (early binding) happens at compile time: the compiler already knows which method
// will run, for example an overload or a normal non-virtual method. Dynamic binding (late binding)
// happens at runtime: a call through a base reference to a virtual method is resolved from the
// actual object type, so the same line of code can run a different method for a StandardShipment,
// an ExpressShipment and so on.
// Q2 (a) Purpose of the sealed keyword on a class:
// A sealed class cannot be inherited. It is used when the class is complete and any derived class
// would break its behaviour, and it also lets the runtime treat the class as final.
// Q2 (b) Sealed class vs sealed method:
// A sealed class stops the whole class from being inherited by anyone. A sealed method stops one
// overridden method from being overridden again further down the hierarchy, while the class itself
// can still be inherited.
// Q2 (c) Can a sealed method be overridden? Why?
// No. Sealing a method means this is the final implementation, and the compiler refuses any
// override below it. Also, only a method that is already an override can be sealed, so it must
// have overridden a virtual method first.
#endregion
using System;
namespace C50_GSatTue_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // a. Create a Driver.
            Driver driver = new Driver("D001", "Ahmed Mohamed", "01000000000");
            // b. Create a DeliveryCenter.
            DeliveryCenter center = new DeliveryCenter("Delivery Center");
            // c. Assign the Driver to the DeliveryCenter (aggregation: the driver exists on its own).
            center.Driver = driver;
            DeliveryAddress address = new DeliveryAddress("Alexandria", "El Geish Road", 12);
            // d. Create one StandardShipment.
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, address);
            // e. Create one ExpressShipment.
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30, address);
            // f. Create one InternationalShipment.
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100, address);
            // g. Add all shipments to the DeliveryCenter.
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            // h. Print all shipments using PrintAllShipments().
            Console.WriteLine(new string('=', 42));
            Console.WriteLine(center.CenterName);
            Console.WriteLine(new string('=', 42));
            Console.WriteLine();
            Console.WriteLine($"Driver : {center.Driver.FullName}");
            Console.WriteLine();
            Console.WriteLine(new string('-', 42));
            Console.WriteLine();
            center.PrintAllShipments();
            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            Shipment[] shipments = { standard, express, international };
            Console.WriteLine(new string('=', 42));
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine(new string('=', 42));
            Console.WriteLine();
            for (int i = 0; i < shipments.Length; i++)
            {
                DeliveryHelper.PrintShipmentDetails(shipments[i]);
            }
            // j. Demonstrate both versions of UpdateWeight().
            Console.WriteLine(new string('=', 42));
            Console.WriteLine("Updating Weight...");
            Console.WriteLine(new string('=', 42));
            Console.WriteLine();
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine();
            // k. Build a Shipment[] holding mixed types and print all of them in a loop.
            //    The array type is Shipment, but each element keeps its real type.
            Console.WriteLine(new string('=', 42));
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine(new string('=', 42));
            Console.WriteLine();
            Shipment[] mixed = { standard, express, international };
            for (int i = 0; i < mixed.Length; i++)
            {
                mixed[i].PrintShipment();
            }
            // l. Demonstrate the sealed class and the sealed method.
            Console.WriteLine(new string('=', 42));
            Console.WriteLine("Sealed Class and Sealed Method...");
            Console.WriteLine(new string('=', 42));
            Console.WriteLine();
            // Sealed class: CompletedShipment is sealed, so it can be used but not inherited.
            // The next line would not compile: public class LateShipment : CompletedShipment { }
            CompletedShipment completed = new CompletedShipment("SH004", "Camera", 1, 70, "12 Dec 2026", address);
            completed.PrintShipment();
            // Sealed method: GenerateCustomsReport() is virtual in InternationalShipment and its
            // override in PriorityInternationalShipment is sealed, so nothing below it can override
            // it again. The next line would not compile:
            // public override string GenerateCustomsReport() { return "..." }
            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Laptop Parts", 4, 150, "Germany", 120, address);
            Console.WriteLine(international.GenerateCustomsReport());
            Console.WriteLine(priority.GenerateCustomsReport());
            Console.WriteLine();
            // The inherited features from Assignment 02 still work.
            Console.WriteLine(new string('=', 42));
            Console.WriteLine("Search and Remove (Assignment 02 features)...");
            Console.WriteLine(new string('=', 42));
            Console.WriteLine();
            Shipment found = center["SH002"];
            if (found != null)
                Console.WriteLine($"Shipment Found: {found.TrackingCode} - {found.Description}");
            else
                Console.WriteLine("Shipment Not Found.");
            if (center.RemoveShipment("SH002"))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");
            Console.WriteLine();
            Console.WriteLine(new string('=', 42));
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine(new string('=', 42));
            Console.WriteLine();
            center.PrintAllShipments();
            Console.WriteLine("Press any key to exit...");
            if (!Console.IsInputRedirected)
                Console.ReadKey();
        }
    }
}
