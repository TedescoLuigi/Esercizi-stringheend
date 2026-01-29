namespace esercizio5
{
    internal class esercizio5
    {
        static void Main(string[] args)
        {
            string voti = "8,5,7,9,6";

            string[] listaVoti = voti.Split(',');

            Console.WriteLine("i voti sono:");
            for (int i = 0; i < listaVoti.Length; i++)
            {
                Console.WriteLine(listaVoti[i]);


            }
        }
    }
}



