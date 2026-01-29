namespace Esercizio9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("inserisci data GG/MM/AAAA");
            string input = Console.ReadLine();
            
            string [] parti = input.Split('/');
            string vartemp;
            vartemp= parti[0];
            parti[0] = parti[2];
            parti[2] = vartemp;
            string dataRiformattata = string.Join("-", parti);
            Console.WriteLine("La data riformattata in AAAA-MM-GG è "+dataRiformattata);

        }
    }
}
