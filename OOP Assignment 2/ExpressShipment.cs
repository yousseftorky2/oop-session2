using System;

namespace SmartDeliveryManagementSystem
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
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

        protected override string ShipmentType
        {
            get { return "Express Shipment"; }
        }

        protected override void PrintExtraInformation()
        {
            Console.WriteLine($"Extra Fee          : {ExtraFee} EGP");
        }
    }
}
