using System;

/*
 ================= Part 01 : Theoretical Questions =================

 Question 1
 a) What is the difference between a class and a struct?
    A class is a reference type: the object is stored on the heap and the variable only
    holds a reference to it, so copying the variable gives two references to the same
    object. A struct is a value type: copying it makes a completely separate copy of the data.
    Classes support inheritance and can be null, but structs cannot inherit from other
    structs or classes (they can only implement interfaces) and they cannot be null
    (unless they are nullable).

 b) Why are classes more suitable than structs for large applications?
    - Classes support inheritance and polymorphism, so we can build class hierarchies and reuse code.
    - Big objects are not copied every time they are passed around, we just pass the
      reference, which is better for performance.
    - Changes made to an object are seen everywhere it is used, which is what we want
      when many parts of the app work on the same data.
    - Classes can be null and can have complex behavior, so they are better for modeling
      real world entities, while structs are meant for small simple values.
    - The code is easier to maintain and extend.


 Question 2
 a) Which class is the parent class?
    Shipment (the base class).

 b) Which class is the child class?
    ExpressShipment (the derived class).

 c) What members are inherited by ExpressShipment?
    It inherits the public TrackingCode property (get and set) from Shipment, plus the
    members every class gets from System.Object (ToString, Equals, GetHashCode, GetType).
    Constructors are not inherited. ExtraFee belongs to ExpressShipment itself.

 d) Why is inheritance better than duplicating the same code in multiple classes?
    - It reuses code: the common members are written once in the parent class.
    - If something needs to change we change it in one place only, so there is less
      chance of bugs and inconsistencies.
    - The code is shorter and easier to read and maintain.
    - It allows polymorphism, for example one array of Shipment can hold any shipment type.
*/

namespace SmartDelivery
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }

    public class Shipment
    {
        private string _trackingCode = "UNKNOWN";
        private string _description = "Unknown";
        private decimal _weight = 1;
        private decimal _deliveryFee = 50;

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return _deliveryFee + (_weight * 5); }
        }

        protected virtual string TypeName
        {
            get { return "Shipment"; }
        }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine(TypeName);
            Console.WriteLine();
            PrintLine("Tracking Code", TrackingCode);
            PrintLine("Description", Description);
            PrintLine("Weight", Weight + " KG");
            PrintLine("Delivery Fee", DeliveryFee + " EGP");
            PrintLine("Destination", Destination.GetFullAddress());
            PrintExtraDetails();
            PrintLine("Estimated Cost", EstimatedCost + " EGP");
        }

        // child classes override this to print their own properties
        protected virtual void PrintExtraDetails()
        {
        }

        protected void PrintLine(string label, object value)
        {
            Console.WriteLine(label.PadRight(20) + ": " + value);
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        protected override string TypeName
        {
            get { return "Standard Shipment"; }
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        protected override string TypeName
        {
            get { return "Express Shipment"; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        protected override void PrintExtraDetails()
        {
            PrintLine("Extra Fee", ExtraFee + " EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        protected override string TypeName
        {
            get { return "International Shipment"; }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        protected override void PrintExtraDetails()
        {
            PrintLine("Destination Country", DestinationCountry);
            PrintLine("Customs Fee", CustomsFee + " EGP");
        }
    }

    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        private Shipment[] _shipments = new Shipment[20];

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;
                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _shipments.Length)
                    return;
                _shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                        return _shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null)
                {
                    _shipments[i].PrintShipment();
                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine();
                }
            }
        }
    }

    internal class Program
    {
        static string ReadText(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }

        // Reads a decimal value and keeps asking until the input is valid.
        static decimal ReadDecimal(string message, bool allowZero)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value) &&
                    (allowZero ? value >= 0 : value > 0))
                {
                    return value;
                }

                if (allowZero)
                    Console.WriteLine("Invalid input. Please enter a number greater than or equal to 0.");
                else
                    Console.WriteLine("Invalid input. Please enter a number greater than 0.");
            }
        }

        static int ReadBuildingNumber()
        {
            int building;

            while (true)
            {
                Console.Write("Building Number: ");

                if (int.TryParse(Console.ReadLine(), out building) && building >= 0)
                    return building;

                Console.WriteLine("Invalid input. Please enter a whole number greater than or equal to 0.");
            }
        }

        static DeliveryAddress ReadAddress()
        {
            string city = ReadText("City: ");
            string street = ReadText("Street: ");
            int building = ReadBuildingNumber();

            return new DeliveryAddress(city, street, building);
        }

        static void AddToCenter(DeliveryCenter center, Shipment shipment)
        {
            if (center.AddShipment(shipment))
                Console.WriteLine("Shipment Added Successfully.");
            else
                Console.WriteLine("Delivery center is full.");
        }

        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();

            Console.WriteLine("Enter Delivery Center Name:");
            center.CenterName = Console.ReadLine();

            Console.WriteLine("\n--- Standard Shipment ---");
            string code1 = ReadText("Tracking Code: ");
            string desc1 = ReadText("Description: ");
            decimal weight1 = ReadDecimal("Weight: ", false);
            decimal fee1 = ReadDecimal("Delivery Fee: ", false);
            DeliveryAddress address1 = ReadAddress();
            StandardShipment standard = new StandardShipment(code1, desc1, weight1, fee1, address1);

            Console.WriteLine("\n--- Express Shipment ---");
            string code2 = ReadText("Tracking Code: ");
            string desc2 = ReadText("Description: ");
            decimal weight2 = ReadDecimal("Weight: ", false);
            decimal fee2 = ReadDecimal("Delivery Fee: ", false);
            DeliveryAddress address2 = ReadAddress();
            decimal extraFee = ReadDecimal("Extra Fee: ", true);
            ExpressShipment express = new ExpressShipment(code2, desc2, weight2, fee2, address2, extraFee);

            Console.WriteLine("\n--- International Shipment ---");
            string code3 = ReadText("Tracking Code: ");
            string desc3 = ReadText("Description: ");
            decimal weight3 = ReadDecimal("Weight: ", false);
            decimal fee3 = ReadDecimal("Delivery Fee: ", false);
            DeliveryAddress address3 = ReadAddress();
            string country = ReadText("Destination Country: ");
            decimal customsFee = ReadDecimal("Customs Fee: ", true);
            InternationalShipment international = new InternationalShipment(code3, desc3, weight3, fee3, address3, country, customsFee);

            Console.WriteLine();
            AddToCenter(center, standard);
            AddToCenter(center, express);
            AddToCenter(center, international);

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Delivery Center : " + center.CenterName);
            Console.WriteLine("========================================");
            Console.WriteLine();
            center.PrintAllShipments();

            Console.Write("Enter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();
            Shipment found = center[searchCode];
            if (found != null)
                Console.WriteLine("Shipment found: " + found.TrackingCode + " - " + found.Description);
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine();
            Console.WriteLine("Enter Tracking Code to Remove:");
            string removeCode = Console.ReadLine();
            if (center.RemoveShipment(removeCode))
                Console.WriteLine("\nShipment Removed Successfully.");
            else
                Console.WriteLine("\nShipment not found.");

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("========================================");
            Console.WriteLine();
            center.PrintAllShipments();

            // Struct Copy Test from Assignment 01
            Console.WriteLine();
            Console.WriteLine("--- Struct Copy Test ---");

            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;

            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine("Original Address: " + original.GetFullAddress());
            Console.WriteLine("Copied Address: " + copy.GetFullAddress());

            Console.ReadLine();
        }
    }
}
