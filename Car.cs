namespace CarDealership
{
    public class Car : Vehicle
    {
        public Car(int id, string model, int year, string color)
            : base(id, model, year, color)
        {
        }

        public override void ShowShortInfo()
        {
            Console.Write("Car ");
            base.ShowShortInfo();
        }
    }
}