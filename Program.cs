namespace ZooV1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal Cow = new Animal();
            Cow.AnimalSetter("Jones",  "Cow", "Herbivore");
            Cow.PrintInfo();

            Animal Elephant = new Animal();
            Elephant.AnimalSetter("Dumbo", "Elephant", "Herbivore");
            Elephant.PrintInfo();

            Animal Giraffe = new Animal();
            Giraffe.AnimalSetter("Malcolm", "Giraffe", "Herbivore");
            Giraffe.PrintInfo();

            Animal Tiger = new Animal();
            Tiger.AnimalSetter("Diego", "Tiger", "Carnivore");
            Tiger.PrintInfo();

            Animal Lion = new Animal();
            Lion.AnimalSetter("Alex", "Lion", "Carnivore");
            Lion.PrintInfo();

            Animal Bear = new Animal();
            Bear.AnimalSetter("Koda", "Bear", "Omnivore");
            Bear.PrintInfo();

            Animal Fox = new Animal();
            Fox.AnimalSetter("Molle", "Fox", "Omnivore");

            List<Animal> herbivore = new List<Animal>();
        }
    }
}
