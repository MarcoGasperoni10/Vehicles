using System;
using System.Collections.Generic;
using System.Text;

namespace BlaisePascal.Vehicles.Domain
{
    public class VehicleOffer : IComparer<VehicleOffer>
    {
        public Vehicle Vehicle { get; }
        public double Price { get; private set; }

        public VehicleOffer(Vehicle vehicle, double price)
        {
            if (price < 0.0)
                throw new ArgumentException("Error: Price of offer must be greater or equal to zero.");

            Vehicle = vehicle;
            Price = price;
        }
    }
}
