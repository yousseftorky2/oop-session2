using System;
using System.Globalization;

namespace SmartDeliveryManagementSystem
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Enter Delivery Center Name: ");
            string centerName = ReadRequiredString();

            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\nEnter Standard Shipment Data");
            StandardShipment standardShipment = new StandardShipment(
                ReadRequiredString("Tracking Code: "),
                ReadRequiredString("Description: "),
                ReadPositiveDecimal("Weight: "),
                ReadPositiveDecimal("Delivery Fee: "),
                ReadAddress());

            Console.WriteLine("\nEnter Express Shipment Data");
            ExpressShipment expressShipment = new ExpressShipment(
                ReadRequiredString("Tracking Code: "),
                ReadRequiredString("Description: "),
                ReadPositiveDecimal("Weight: "),
                ReadPositiveDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadNonNegativeDecimal("Extra Fee: "));

            Console.WriteLine("\nEnter International Shipment Data");
            InternationalShipment internationalShipment = new InternationalShipment(
                ReadRequiredString("Tracking Code: "),
                ReadRequiredString("Description: "),
                ReadPositiveDecimal("Weight: "),
                ReadPositiveDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadRequiredString("Destination Country: "),
                ReadNonNegativeDecimal("Customs Fee: "));

            AddAndPrintResult(center, standardShipment);
            AddAndPrintResult(center, expressShipment);
            AddAndPrintResult(center, internationalShipment);

            // Print all shipments.
            center.PrintAllShipments();

            // Search by using the string indexer.
            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = ReadRequiredString();
            Shipment? foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // Remove one shipment.
            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = ReadRequiredString();

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // Print the shipments that remain.
            Console.WriteLine("\nRemaining Shipments");
            center.PrintAllShipments();
        }

        static void AddAndPrintResult(DeliveryCenter center, Shipment shipment)
        {
            if (center.AddShipment(shipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            else
            {
                Console.WriteLine("Delivery Center is full.");
            }
        }

        static DeliveryAddress ReadAddress()
        {
            Console.WriteLine("Destination Address:");
            string city = ReadRequiredString("City: ");
            string street = ReadRequiredString("Street: ");
            int buildingNumber = ReadInteger("Building Number: ");

            return new DeliveryAddress(city, street, buildingNumber);
        }

        static string ReadRequiredString(string message = "")
        {
            while (true)
            {
                Console.Write(message);
                string value = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }

                Console.WriteLine("Input cannot be empty. Try again.");
            }
        }

        static decimal ReadPositiveDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (TryReadDecimal(input, out decimal value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Enter a number greater than zero.");
            }
        }

        static decimal ReadNonNegativeDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (TryReadDecimal(input, out decimal value) && value >= 0)
                {
                    return value;
                }

                Console.WriteLine("Enter zero or a positive number.");
            }
        }

        static bool TryReadDecimal(string input, out decimal value)
        {
            return decimal.TryParse(
                       input,
                       NumberStyles.Number,
                       CultureInfo.InvariantCulture,
                       out value)
                   || decimal.TryParse(
                       input,
                       NumberStyles.Number,
                       CultureInfo.CurrentCulture,
                       out value);
        }

        static int ReadInteger(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int value))
                {
                    return value;
                }

                Console.WriteLine("Enter a valid whole number.");
            }
        }
    }
}
