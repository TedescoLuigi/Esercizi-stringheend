namespace Esercizio4
{
    internal class esercizio4
    {
        static void Main(string[] args)
        {
            string frase, frase2;
            Console.WriteLine("Inserisci una frase...");
            frase = Console.ReadLine();

            frase2 = frase.Replace("brutta", "***");

            if (frase2 == frase)
            {
                Console.WriteLine("la frase non si puo censurare");

            }
            else
            {
                Console.WriteLine("la frase censurata è");
                Console.WriteLine(frase2);

            }
        }
    }
}
