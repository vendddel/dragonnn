namespace asd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Place> dragonPlace = FileManager.ReadPlaces("places.csv");
            foreach (Place item in dragonPlace)
            {
                item.WriteDragon();
            }
            Console.WriteLine(dragonPlace.Count);
        }
    }
}
