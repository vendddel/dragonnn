using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace asd
{
    public class Place
    {
        public string country { get; set; }
        public string closestCity { get; set; }
        public int dragonCapacity { get; set; }
        public string name { get; set; }
        public double foodStorage { get; set; }
        public int money { get; set; }
        public int locationId { get; set; }
        private  List<Dragon> Dragons { get;set;}

        public Place(string[] data)
        {
            this.country = data[0];
            this.closestCity = data[1];
            this.dragonCapacity = int.Parse(data[2]);
            this.name = data[3];
            this.foodStorage = double.Parse(data[4].Replace('.', ','));
            this.money = int.Parse(data[5]);
            this.locationId = int.Parse(data[6]);
            Dragons = new List<Dragon>();

        }
        public Place(string country, string closestCity, int dragonCapacity, string name, double foodStorage, int money, int locationId)
        {
            this.country = country;
            this.closestCity = closestCity;
            this.dragonCapacity = dragonCapacity;
            this.name = name;
            this.foodStorage = foodStorage;
            this.money = money;
            this.locationId = locationId;
            Dragons = new List<Dragon>();

        }
        public override string ToString()
        {
            string temp = $"{country} | {closestCity} | {dragonCapacity} | {name} | {foodStorage} | {money} | {locationId}";
            string temp2 = String.Join(';', Dragons);
            temp += temp2;
            return temp;
           // return $"adatok: {country}, {closestCity}, {dragonCapacity}, {name}, {foodStorage}, {money}, {locationId}";
        }

        public void AddDragon(Dragon dragon)
        {
            Dragons.Add(dragon);
        }

        public void WriteDragon()
        {
            Console.WriteLine(String.Join('\n',Dragons));
        }
    }
}
