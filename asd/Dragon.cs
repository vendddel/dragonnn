using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace asd
{
    public class Dragon
    {
        public string color { get; set; }
        public string name { get; set; }
        public string species { get; set; }
        public string element { get; set; }
        public double wingSpan { get; set; }
        public int age { get; set; }
        public int headCunt { get; set; }
        public double dailyFood { get; set; }
        public int locationId { get; set; }
        public Dragon(string[] data)
        {
            this.color = data[0];
            this.name = data[1];
            this.species = data[2];
            this.element = data[3];
            this.wingSpan = double.Parse(data[4].Replace('.', ','));
            this.age = int.Parse(data[5]);
            this.headCunt = int.Parse(data[6]);
            this.dailyFood = double.Parse(data[7].Replace('.', ','));
            this.locationId = int.Parse(data[8]);
        }        
        public Dragon(string color, string name, string species,string element ,double wingSpan, int age, int headCunt, double dailyFood, int locationId)
        {
            this.color = color;
            this.name = name;
            this.species = species;
            this.element = element;
            this.wingSpan = wingSpan;
            this.age = age;
            this.headCunt = headCunt;
            this.dailyFood = dailyFood;
            this.locationId = locationId;
        }

        public override string ToString()
        {
            return $" {color} | {name} | {species} | {element} | {wingSpan} | {age} | {headCunt} | {dailyFood} | {locationId}";
        }



        public double Feed(double weight)
        {
            return weight - dailyFood;
        }
    }
}
