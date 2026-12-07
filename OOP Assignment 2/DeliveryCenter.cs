using System;

namespace SmartDeliveryManagementSystem
{
    public class DeliveryCenter
    {
        private readonly Shipment?[] Shipments;
        private int _count;

        public string CenterName { get; private set; }

        public DeliveryCenter(string centerName)
        {
            if (string.IsNullOrWhiteSpace(centerName))
                throw new ArgumentException("Center name cannot be empty.");

            CenterName = centerName.Trim();
            Shipments = new Shipment?[20];
            _count = 0;
        }

        // Integer indexer: get or replace a shipment by position.
        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _count)
                {
                    return Shipments[index];
                }

                return default;
            }
            set
            {
                if (index >= 0 && index < _count && value != null)
                {
                    Shipments[index] = value;
                }
            }
        }

        // String indexer: find a shipment by tracking code.
        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                for (int i = 0; i < _count; i++)
                {
                    if (Shipments[i] != null &&
                        string.Equals(
                            Shipments[i]!.TrackingCode,
                            trackingCode,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        return Shipments[i];
                    }
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= Shipments.Length)
            {
                return false;
            }

            Shipments[_count] = shipment;
            _count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (Shipments[i] != null &&
                    string.Equals(
                        Shipments[i]!.TrackingCode,
                        trackingCode,
                        StringComparison.OrdinalIgnoreCase))
                {
                    // Move the following shipments one position to the left.
                    for (int j = i; j < _count - 1; j++)
                    {
                        Shipments[j] = Shipments[j + 1];
                    }

                    Shipments[_count - 1] = null;
                    _count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine("==========================================");

            if (_count == 0)
            {
                Console.WriteLine("No shipments in this center.");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                Shipments[i]!.PrintShipment();
            }
        }
    }
}
