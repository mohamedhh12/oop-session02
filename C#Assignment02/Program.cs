

using System;

namespace SmartDeliveryManagement
{
    #region structs and classes
    // =========================================
    // Part 1: DeliveryAddress Struct
    #region struct DeliveryAddress
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber}, {Street}, {City}";
        }
    }
    #endregion

    // =========================================
    // Part 2: Base Shipment Class
    #region class Shipment

    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // Constructor 1
        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid tracking code.");

            this.trackingCode = trackingCode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

            Destination = new DeliveryAddress(
                "Unknown", "Unknown", 0
            );
        }

        // Constructor 2
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid tracking code.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid description.");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than zero.");

            if (deliveryFee <= 0)
                throw new ArgumentException("Delivery fee must be greater than zero.");

            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }
    #endregion

    // =========================================
    // Part 3: StandardShipment
    #region class StandardShipment inherits Shipment
    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n--- Standard Shipment ---");
            base.PrintShipment();
        }
    }
    #endregion

    // =========================================
    // Part 4: ExpressShipment
    #region class ExpressShipment inherits Shipment
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0)
                throw new ArgumentException("Extra fee cannot be negative.");

            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n--- Express Shipment ---");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }
    }
    #endregion

    // =========================================
    // Part 5: InternationalShipment
    #region class InternationalShipment inherits Shipment
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Invalid destination country.");

            if (customsFee < 0)
                throw new ArgumentException("Customs fee cannot be negative.");

            this.destinationCountry = destinationCountry;
            this.customsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\n--- International Shipment ---");
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
        }
    }
    #endregion

    // =========================================
    // Part 6: DeliveryCenter Class
    #region class DeliveryCenter
    public class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];

        public string CenterName { get; set; }

        private int count = 0;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public int Count
        {
            get { return count; }
        }

        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];

                return null;
            }
        }

        // Tracking Code Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return null;
            }
        }

        // Add Shipment
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= shipments.Length)
                return false;

            shipments[count] = shipment;
            count++;

            return true;
        }

        // Remove Shipment
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null;
                    count--;

                    return true;
                }
            }

            return false;
        }

        // Print All Shipments
        public void PrintAllShipments()
        {
            Console.WriteLine($"\nCenter Name: {CenterName}");
            Console.WriteLine($"Total Shipments: {count}");

            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
            }
        }
    }
    #endregion
    #endregion
    // =========================================
    // Part 7: Program Main

    internal class Program
    {

        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions 
            #region Q1
            #region compare and contrast the concepts of class and struct in C#.
            #region classe 
            Console.WriteLine("\rClass:");
            Console.WriteLine("1 => Reference Type");
            Console.WriteLine("2 => Stores a reference to the object"); 
            Console.WriteLine("3 => Supports inheritance");
            Console.WriteLine("4 => Can be assigned null");
            Console.WriteLine("5 => Suitable for complex objects ");

            #endregion
            #region struct
            Console.WriteLine("\rStruct:");
            Console.WriteLine("1 => Value Type");
            Console.WriteLine("2 => Stores the actual value");
            Console.WriteLine("3 => Does not support class inheritance");
            Console.WriteLine("4 => Cannot be null by default");
            Console.WriteLine("5 => Suitable for small data structures");

            #endregion
            #endregion
            #endregion
            #region Q2 
            //Why are classes more suitable than structs for large applications?
            Console.WriteLine(" Classes are more suitable for large applications because they support inheritance, polymorphism, and code reusability. They make applications easier to organize, maintain, and extend. ");
            #endregion
            #endregion

            Console.WriteLine("================================");
            #region part 02 : Practical Questions
            Console.WriteLine("A => Shipment is the parent class (base class). ");
            Console.WriteLine("B => ExpressShipment is the child class (derived class). ");
            Console.WriteLine("C => ExpressShipment inherits the TrackingCode property from Shipment. ");
            Console.WriteLine("D => Inheritance allows us to reuse common code instead of writing it repeatedly. This makes the code easier to maintain, reduces duplication, and allows us to extend classes with additional features. ");
            #endregion
            Console.WriteLine("================================");

            Console.WriteLine("================================");
            Console.WriteLine(" SMART DELIVERY MANAGEMENT SYSTEM");
            Console.WriteLine("================================");

            Console.Write("Enter Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            // Standard Shipment
            Console.WriteLine("\nEnter Standard Shipment Data:");

            StandardShipment standard = new StandardShipment(
                ReadText("Tracking Code: "),
                ReadText("Description: "),
                ReadDecimal("Weight: "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress()
            );

            // Express Shipment
            Console.WriteLine("\nEnter Express Shipment Data:");

            ExpressShipment express = new ExpressShipment(
                ReadText("Tracking Code: "),
                ReadText("Description: "),
                ReadDecimal("Weight: "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadDecimal("Extra Fee: ")
            );

            // International Shipment
            Console.WriteLine("\nEnter International Shipment Data:");

            InternationalShipment international = new InternationalShipment(
                ReadText("Tracking Code: "),
                ReadText("Description: "),
                ReadDecimal("Weight: "),
                ReadDecimal("Delivery Fee: "),
                ReadAddress(),
                ReadText("Destination Country: "),
                ReadDecimal("Customs Fee: ")
            );

            // Add Shipments
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // Print All
            center.PrintAllShipments();

            // Search Using Indexer
            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine("\nShipment Found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            // Remove Shipment
            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");

            // Print Remaining Shipments
            Console.WriteLine("\nRemaining Shipments:");
            center.PrintAllShipments();

            Console.ReadKey();
        }

        // =====================================
        // Input Helper Methods
        // =====================================
        #region methods 
        #region  ReadTex
        static string ReadText(string message)
        {
            string value;

            do
            {
                Console.Write(message);
                value = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(value));

            return value;
        }
        #endregion
        #region ReadDecimal
        static decimal ReadDecimal(string message)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Please enter a valid number.");
            }
        }
        #endregion
        #region ReadAddress

        static DeliveryAddress ReadAddress()
        {
            Console.WriteLine("Enter Destination Address:");

            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int buildingNumber;

            while (true)
            {
                Console.Write("Building Number: ");

                if (int.TryParse(Console.ReadLine(), out buildingNumber))
                    break;

                Console.WriteLine("Please enter a valid building number.");
            }

            return new DeliveryAddress(city, street, buildingNumber);
        }
        #endregion
        #endregion
    }
}
