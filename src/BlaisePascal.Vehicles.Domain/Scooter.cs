namespace BlaisePascal.Vehicles.Domain
{
    public class Scooter : Vehicle
    {
        public bool HasHelmet { get; private set; }

        public Scooter(string model, string plate, bool hasHelmet) : base(model, plate)
        {
            HasHelmet = hasHelmet;
        }

        public void AddHelmet()
        {
            HasHelmet = true;
        }

        public void RemoveHelmet()
        {
            HasHelmet = false;
        }
    }
}
