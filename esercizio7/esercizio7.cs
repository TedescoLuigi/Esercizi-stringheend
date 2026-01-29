namespace esercizio7
{
    internal class esercizio7
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserisci una parola o una frase");
            string parola = Console.ReadLine();
            int c = 0;

            for (int i = 0; i < parola.Length; i++)
            {
                if (parola[i] == 'a' || parola[i] == 'A')
                {
                    c++;
                }

            }
            Console.WriteLine($"La lettera 'a' appare {c} volte nella parola o frase inserita");
        }
    }
}
