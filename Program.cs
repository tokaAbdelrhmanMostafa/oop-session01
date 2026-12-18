namespace oop_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryAddress deliveryAddress01 = new DeliveryAddress("New York", "Main Street", 123);
            //Console.WriteLine(deliveryAddress01.GetFullAddress());
            //DeliveryAddress deliveryAddress02 = deliveryAddress01;
            //Console.WriteLine(deliveryAddress02.GetFullAddress());
            //deliveryAddress02.BuildingNumber = 111;
            //deliveryAddress02.city = "Los Angeles";
            //Console.WriteLine(deliveryAddress01.GetFullAddress());

            //Console.WriteLine(deliveryAddress02.GetFullAddress());


            DeliveryCenter DeliveryCenter01 = new DeliveryCenter();
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("enter shipment Description");
                string description = Console.ReadLine();

                Console.WriteLine("enter shipment weight");
                double weight = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("enter shipment Delivery Free");
                decimal deliveryFree = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("enter shipment Tracking Code");
                string trackingCode = Console.ReadLine();

                shipmet shipmet = new shipmet(description, weight, deliveryFree, trackingCode);
                DeliveryCenter01.AddShipment(shipmet);
            }

            // Print 3 shipments using Integer Indexer
            for (int i = 0; i < 3; i++)
            {
                shipmet shipment = DeliveryCenter01[i];
               shipment.PrintShipment();
            }
            Console.WriteLine("Enter the  TraceCode");
            if (DeliveryCenter01[Console.ReadLine()].GetTrackingCode() != null)
            {
                Console.WriteLine("Shipment found");
            }
            else
            {
                Console.WriteLine("Shipment not found.");

            }
        }
    }
}