using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PokemonCollection
{
    internal class Pokemon
    {
        private readonly string[] AvailableTypes = { "Fighting", "Water", "Fire", "Energy", "Fairy", "Normal", "Steel", "Dark" };
        //private const string WaterType = "Water";
        //private const string FireType = "Fire";
        //private const string EnergyType = "Energy";

        public string Name { get; set; }
        public int Level { get; set; }

        private string _type;
        public string Type
        {
            get { return _type; }
            set 
            { 
                if(Array.Exists(AvailableTypes, element => element.Equals(value)))
                {
                    _type = value; 
                }
                else
                {
                    throw new ArgumentException($"{value} is geen geldig type.");
                }
            }
        }

        public Pokemon(string name)
        {
            this.Name = name;
            this.Level = 0;
        }

        public override string ToString()
        {
            return this.Name;
        }

    }
}
