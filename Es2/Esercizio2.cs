namespace Esercizio_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Esercizio 2");
            Console.WriteLine("Inserisci il tuo indirizzo email");
            string mail = Console.ReadLine();
            mail = mail.ToUpper();



            string[] parti = mail.Split('@');
            string dominio = parti[1];

            Console.WriteLine(dominio);


        }
    }
}