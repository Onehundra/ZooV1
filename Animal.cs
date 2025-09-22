using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace ZooV1
{
    public class Animal
    {
        public string Name {  get; set; }
        private string Species {  get; set; }
        public string Diet { get; set; }


        public void AnimalSetter(string name, string species, string diet)
        {
            Name = name;
            Species = species;
            Diet = diet;
            
        }

        public void MakeSound()
        {
            Console.WriteLine("Some sound!");
        }
        
        public void PrintInfo()
        {
            Console.WriteLine($"Name: {Name}, Species: {Species}");
        }
        public string GetSpecies(string species)
        {
            Species = species;
            return species;
        }
    }

    
}
