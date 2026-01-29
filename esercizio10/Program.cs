namespace esercizio10
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("Inserisci una parola: ");
            string parola = Console.ReadLine();


            parola = parola.ToUpper();

            bool Palindroma = true;
            int lunghezza = parola.Length;

            for (int i = 0; i < lunghezza / 2; i++)
            {
                if (parola[i] != parola[lunghezza - 1 - i])
                {
                    Palindroma = false;

                }
            }

            Console.WriteLine(Palindroma);



        }
    }
}

