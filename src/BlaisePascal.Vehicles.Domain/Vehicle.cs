namespace BlaisePascal.Vehicles.Domain
{
    public class Vehicle
    {
        public string Plate { get; private set; }

        public Vehicle(string plate)
        {
            if (plate.Length != 7 || !char.IsLetter(plate[0]) || !char.IsLetter(plate[1]) || !char.IsDigit(plate[2]) || !char.IsDigit(plate[3]) || !char.IsDigit(plate[4]) || !char.IsLetter(plate[5]) || !char.IsLetter(plate[6]))
                throw new ArgumentException("Error: License plate must follow this pattern 'AB123CD.'");

            Plate = plate;
        }
    }
}
