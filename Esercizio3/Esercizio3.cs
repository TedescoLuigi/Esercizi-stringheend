namespace Esercizio3
{
    internal class Esercizio3
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 3");

            Console.WriteLine("Inserisci il tuo nome:");
            string nome = Console.ReadLine();

            Console.WriteLine("Inserisci il tuo cognome:");
            string cognome = Console.ReadLine();
          
            char inizialeNome = nome[0];
            char inizialeCognome = cognome[0];

            Console.WriteLine(inizialeNome + "." + inizialeCognome);
           
        }
    }
}
