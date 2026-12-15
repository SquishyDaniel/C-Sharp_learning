namespace opdracht13;

class Program
{
    static void Main(string[] args)
    {
        int[] nummer_lijst = new int[5];
        int loop = 0;

        while (loop < 5)
        {
            string input_nummer = Console.ReadLine();
            
            if (int.TryParse(input_nummer, out int result))
            {
                nummer_lijst[loop] = result;
            }

            loop++;
        }

        for (int i = 0; i < nummer_lijst.Length; i++)
        {
            Console.WriteLine(nummer_lijst[i]);
        }
            

        /* Ik kom hier nog op terug. Moet tekst toevoegen om te vragen voor de nummers en ik moet zorgen dat de loop blijft
         gaant todat ik 5 nummers heb gehad.*/


    }
}    