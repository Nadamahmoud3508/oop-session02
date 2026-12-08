
using Assignment01s01;
using Assignment02S02;
using System;

namespace Assignment01S01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 01: Theoretical Questions

            #region Q1

            //Question 1

            // a. structs are value types, while classes are reference types.
            //structs are stored on the stack, while classes are stored on the heap.
            //structs are typically used for small, lightweight objects, while classes are used for larger, more complex objects.
            //structs do not support inheritance, while classes do.

            // b. because structs are lightweight and do not require heap allocation, they can be more efficient in terms of memory usage and performance for small objects. 

            //------------------------------------------------------------------

            //Question 2

            // a. Shipment class
            // b. ExpressShipment class
            // c. TrackingCode
            // d. it makes code more organized and easier to read,reuasnble and maintainable.

            #endregion



            // Part 02: Practical


            // 1. Create DeliveryCenter

            Console.Write("Enter Center Name: ");
            string? centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);


            // Helper Methods

            string ReadNonEmpty(string? message)
            {
                string? value;

                do
                {
                    Console.Write(message);
                    value = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(value))
                        Console.WriteLine("Invalid Input. Try Again.");

                } while (string.IsNullOrWhiteSpace(value));

                return value;
            }

            decimal ReadPositiveDecimal(string? message)
            {
                decimal value;

                do
                {
                    Console.Write(message);

                    if (!decimal.TryParse(Console.ReadLine(), out value)
                        || value <= 0)
                    {
                        Console.WriteLine("Invalid Input. Enter a positive number.");
                    }
                    else
                    {
                        break;
                    }

                } while (true);

                return value;
            }

            decimal ReadNonNegativeDecimal(string message)
            {
                decimal value;

                do
                {
                    Console.Write(message);

                    if (!decimal.TryParse(Console.ReadLine(), out value)
                        || value < 0)
                    {
                        Console.WriteLine("Invalid Input. Enter zero or a positive number.");
                    }
                    else
                    {
                        break;
                    }

                } while (true);

                return value;
            }

            DeliveryAddress ReadAddress()
            {
                string? city = ReadNonEmpty("Enter City: ");
                string? street = ReadNonEmpty("Enter Street: ");

                int buildingNumber;

                do
                {
                    Console.Write("Enter Building Number: ");

                    if (!int.TryParse(Console.ReadLine(), out buildingNumber)
                        || buildingNumber <= 0)
                    {
                        Console.WriteLine("Invalid Building Number.");
                    }
                    else
                    {
                        break;
                    }

                } while (true);

                return new DeliveryAddress(city, street, buildingNumber);
            }


            // 2. Create StandardShipment

            Console.WriteLine("\n--- Standard Shipment ---");

            string? trackingCode1 = ReadNonEmpty("Enter Tracking Code: ");
            string? description1 = ReadNonEmpty("Enter Description: ");
            decimal weight1 = ReadPositiveDecimal("Enter Weight: ");
            decimal deliveryFee1 = ReadPositiveDecimal("Enter Delivery Fee: ");

            DeliveryAddress address1 = ReadAddress();

            StandardShipment standard = new StandardShipment(
                trackingCode1,
                description1,
                weight1,
                deliveryFee1,
                address1
            );


            // 3. Create ExpressShipment

            Console.WriteLine("\n--- Express Shipment ---");

            string trackingCode2 = ReadNonEmpty("Enter Tracking Code: ");
            string description2 = ReadNonEmpty("Enter Description: ");
            decimal weight2 = ReadPositiveDecimal("Enter Weight: ");
            decimal deliveryFee2 = ReadPositiveDecimal("Enter Delivery Fee: ");

            DeliveryAddress address2 = ReadAddress();

            decimal extraFee = ReadNonNegativeDecimal("Enter Extra Fee: ");

            ExpressShipment express = new ExpressShipment(
                trackingCode2,
                description2,
                weight2,
                deliveryFee2,
                address2,
                extraFee
            );


            // 4. Create InternationalShipment

            Console.WriteLine("\n--- International Shipment ---");

            string trackingCode3 = ReadNonEmpty("Enter Tracking Code: ");
            string description3 = ReadNonEmpty("Enter Description: ");
            decimal weight3 = ReadPositiveDecimal("Enter Weight: ");
            decimal deliveryFee3 = ReadPositiveDecimal("Enter Delivery Fee: ");

            DeliveryAddress address3 = ReadAddress();

            string country = ReadNonEmpty("Enter Destination Country: ");
            decimal customsFee = ReadNonNegativeDecimal("Enter Customs Fee: ");

            InternationalShipment international = new InternationalShipment(
                trackingCode3,
                description3,
                weight3,
                deliveryFee3,
                address3,
                country,
                customsFee
            );


            // 5. Add Shipments to DeliveryCenter

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // 6. Print All Shipments

            Console.WriteLine("\n--- All Shipments ---");

            center.PrintAllShipments();


            // 7. Search using String Indexer

            Console.Write("\nEnter Tracking Code to Search: ");
            string? searchCode = Console.ReadLine();

            Shipment result = center[searchCode];

            if (result != null)
            {
                Console.WriteLine("\nShipment Found:");
                result.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // 8. Remove Shipment

            Console.Write("\nEnter Tracking Code to Remove: ");
            string? removeCode = Console.ReadLine();

            bool isRemoved = center.RemoveShipment(removeCode);

            if (isRemoved)
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            // 9. Print Remaining Shipments

            Console.WriteLine("\n--- Remaining Shipments ---");

            center.PrintAllShipments();




        }
    }
}
