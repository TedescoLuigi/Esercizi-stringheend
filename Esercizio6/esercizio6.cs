namespace Esercizio6
{
    internal class esercizio6
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserisci nome file con la sua estenzione");
            string nomefile = Console.ReadLine();

            int l=nomefile.Length;
            int punto = nomefile.LastIndexOf('.');
            int sottrazione = l - punto;
            string estenzione = nomefile.Substring(punto + 1, sottrazione - 1);
            Console.WriteLine($"L'estenzione del file è: {estenzione}");
        }
    }
}
