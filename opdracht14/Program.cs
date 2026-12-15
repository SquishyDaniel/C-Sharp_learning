namespace opdracht14;

class Program
{
    static void Main(string[] args)
    {
        /* Zonder te kijken is de output van de volgende code: 60 en 50? */
        
        int[,] tabel = { { 10, 20 }, { 30, 40 }, { 50, 60 } };
        Console.WriteLine(tabel[2, 1]);
        Console.WriteLine(tabel[0, 0] + tabel[1, 1]);
    }
}