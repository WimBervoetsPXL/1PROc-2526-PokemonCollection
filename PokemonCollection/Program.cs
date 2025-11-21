namespace PokemonCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //string[] pokemons = new string[6];
            //pokemons[0] = "Pikachu";
            //pokemons[1] = "Bulbasaur";
            //pokemons[2] = "Charmander";
            //pokemons[3] = "Squirtle";

            //Console.WriteLine(pokemons[0]);

            //Array.Clear(pokemons, 2, 1);
            ////pokemons[2] = null;

            //PrintPokemonRoster(pokemons);

            //string[] secondDeck = { "Pikachu", "Charmander", "Bulbasaur","Squirtle", "Eevee", "Geo" };

            //Console.WriteLine($"Valid roster: {IsValidPokemonRosterSize(pokemons)}");

            try
            {
                Pokemon[] pokemons = new Pokemon[6];
                pokemons[0] = new Pokemon("Pikachu")
                {
                    Type = "Energy",
                    Level = 1,
                };
                pokemons[1] = new Pokemon("Charmander")
                {
                    Type = "Fire",
                    Level = 3,
                };
                //pokemons[2] = new Pokemon("Bulbasaur")
                //{
                //    Type = "Grass",
                //    Level = 3,
                //};

                Console.WriteLine(pokemons[0].ToString());

                Array.Clear(pokemons, 2, 1);

                PrintPokemonRoster(pokemons);

                if (IsValidPokemonRosterSize(pokemons))
                {
                    Console.WriteLine("De array heeft een geldige lengte");
                }

                Pokemon[] secondDeck = new Pokemon[]
                {
                    new Pokemon("Charmander") { Level = 1, Type = "Fire" },
                    new Pokemon("Pikachu") 
                    { 
                        Level = 1, 
                        Type = "Energy" 
                    },
                    new Pokemon("Eevee") { Level = 1, Type = "Normal" },
                    new Pokemon("Bulbasaur") { Level = 1, Type = "Water" },
                    new Pokemon("Machamp") { Level = 1, Type = "Fighting" },
                    new Pokemon("John Doe") { Level = 6, Type = "Fairy" },
                };

                PrintPokemonRoster(secondDeck);

                Trainer trainer1 = new Trainer()
                {
                    FullName = "Wim Bervoets",
                    Pokemons = pokemons
                };
                Trainer trainer2 = new Trainer()
                {
                    FullName = "Ash",
                    Pokemons = secondDeck
                };

                Pokemon temp = trainer1.Pokemons[0];
                trainer1.Pokemons[0] = trainer2.Pokemons[0];
                trainer2.Pokemons[0] = temp;

                PrintPokemonRoster(trainer1.Pokemons);
                PrintPokemonRoster(trainer2.Pokemons);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }

        static void PrintPokemonRoster(Pokemon[] roster)
        {
            foreach (Pokemon element in roster)
            {
                Console.WriteLine(element);
            }
        }

        static bool IsValidPokemonRosterSize(Pokemon[] roster)
        {
            return (roster.Length == 6);
        }

        static void PrintPokemonRoster(string[] roster)
        {
            foreach (string pokemon in roster)
            {
                Console.WriteLine(pokemon);
            }
        }

        static bool IsValidPokemonRosterSize(string[] roster)
        {
            return (roster.Length == 6);
        }

    }
}
