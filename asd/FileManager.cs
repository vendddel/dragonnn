using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace asd
{
    public class FileManager
    {
        private static List<Dragon> ReadDragons(string filename)
        {
            List<Dragon> dragons = new();
            try
            {
                foreach (string line in File.ReadAllLines(filename,Encoding.UTF8).Skip(1))
                {
                    string[] temp = line.Split(';');
                    if (temp.Length == 9)
                    {
                        dragons.Add(new Dragon(temp));
                    }
                }
                return dragons;
            }
            catch (Exception Error)
            {

                Console.WriteLine(Error.Message);
                return null;
            }
        }
        public static List<Place> ReadPlaces(string filename)
        {
            try
            {
                List<Place> places = new();
                //beolvassa a helyeket
                foreach (string line in File.ReadAllLines(filename,Encoding.UTF8).Skip(1))
                {
                    string[] temp = line.Split(';');
                    if(temp.Length == 7)
                    {
                        places.Add(new Place(temp));
                    }
                }
                //elhelyezi a sarkanyokat
                List<Dragon> dragons = ReadDragons("dragons.csv");
                foreach (Dragon item in dragons)
                {
                    foreach (Place locationIdHelper in places)
                    {
                        if (item.locationId == locationIdHelper.locationId)
                        {
                            locationIdHelper.AddDragon(item);

                        }
                    }
                }
                return places;
            }
            catch (Exception Error)
            {

                Console.WriteLine(Error.Message);
                return null;
            }
        }
    }
}
